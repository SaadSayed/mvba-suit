using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using Raven.Client.Documents;
using Raven.Client.Documents.Linq;

using SuitSystem.Core.Collections;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;

using IEnumerableTExtensions = System.Collections.Generic.IEnumerableTExtensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class ProcessTdhcaMobileHomeLiens : RequestHandler<ProcessTdhcaMobileHomeLiens.Request, string>
	{
		private readonly IMediator _mediator;
		private readonly IRavenDbRepository _ravenDbRepository;
		private readonly LruCache<string, TdhcaResponseFileRecord> _responseCache;

		[System.Diagnostics.DebuggerStepThrough]
		public ProcessTdhcaMobileHomeLiens(
			IMediator mediator,
			IRavenDbRepository ravenDbRepository)
		{
			_mediator = mediator;
			_ravenDbRepository = ravenDbRepository;
			_responseCache = new LruCache<string, TdhcaResponseFileRecord>(1000);
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<string>
		{
			public string TdhcaFilePath { get; }

			public Request(string tdhcaFilePath)
			{
				TdhcaFilePath = tdhcaFilePath;
			}
		}

		protected override string Handle(Request request)
		{
			var inputs = _mediator.Send(new ReadTdhcaMobileHomeFile.Request(request.TdhcaFilePath)).Result;
			// ReSharper disable once PossibleNullReferenceException
			var jurisdictionKey = Path.GetFileNameWithoutExtension(request.TdhcaFilePath).Split(' ')[0];
			var records = ProcessInputs(inputs, jurisdictionKey);


			// ReSharper disable once PossibleNullReferenceException
			var resultFilePath = request.TdhcaFilePath.Replace(".csv"," Response.csv");
			_mediator.Send(new WriteTdhcaMobileHomeResponseFile.Request(resultFilePath, records)).Wait();
			return resultFilePath;
		}

		private IEnumerable<TdhcaResponseFileRecord> ProcessInputs(IEnumerable<TdhcaFileRecord> inputs, string jurisdictionKey)
		{
			List<AccountAuditSearchIndexRow> accounts;
			
			var jurisdiction = _mediator.GetJurisdiction(jurisdictionKey);
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = session.Query<AccountAuditSearchIndexRow, AccountAuditSearchIndex>()
					.Where(x => x.JurisdictionKey == jurisdictionKey)
					.ProjectInto<AccountAuditSearchIndexRow>();
				accounts = session.GetAllFrom(query).ToList();
			}
			var accountLookup = accounts.GroupBy(x => x.AccountNumber.TrimStart('0')).ToDictionary(x => x.Key, x => x.ToList());

			var geoLookup = accounts
				.Where(x => !string.IsNullOrEmpty(x.GeoNumber))
				.GroupBy(x =>
				{
					var tempGeo = x.GeoNumber.TrimStart('0').Replace("-", "");
					return tempGeo;
				})
				.ToDictionary(x => x.Key, x => x.ToList());

			var geoLookupStripLastSixDigits = accounts
				.Where(x=>!string.IsNullOrEmpty(x.GeoNumber) && x.GeoNumber.Length > 6)
				.GroupBy(x =>
				{
					var tempGeo = x.GeoNumber.TrimStart('0').Replace("-","");
					return tempGeo.Substring(0, Math.Max(tempGeo.Length-6, 0));
				})
				.ToDictionary(x => x.Key, x => x.ToList());

			var keepDeleteCategories = MobileHomeLienKeepDeleteCategory.GetAll().OrderBy(x => x.ProcessOrder).ToList();


			foreach (var theirData in inputs)
			{
				var result = theirData.MapTo<TdhcaResponseFileRecord>();
				// ReSharper disable once ConditionIsAlwaysTrueOrFalse
				if (jurisdiction is null)
                    // ReSharper disable HeuristicUnreachableCode
                {
					result.Comments.Add("no Jurisdiction with code " + jurisdictionKey);
				}
                // ReSharper restore HeuristicUnreachableCode
                else
				{
					result.JurisdictionCodeAndName = jurisdiction.JurisdictionCode + " " + jurisdiction.ContractSortName;
				}


				// First, look for the roll account number from the lien file in the account 
				// number field after removing leading zeros from the account number field.

				{
					if (accountLookup.TryGetValue(theirData.RollAccountNumber, out var accountMatches))
					{
						if (accountMatches.Count == 1)
						{
							result.HowAccountsNumbersMatch = "Roll Account Number matched to account number without leading zeros";
							Map(theirData, accountMatches.First(), result, keepDeleteCategories);
							yield return result;
							continue;
						}

						var matchingAccountNumbers = accountMatches.Select(x => x.AccountNumber).Join(" ");
						result.MultipleMatchesDetails.Add($"Roll Account Number {theirData.RollAccountNumber} matches multiple accounts ({matchingAccountNumbers}) when attempting to match to account number without leading zeros");
					}
				}

				// Match the roll account number stripped of leading zeros
				// and dashes or asterisks to the account number without leading zeros.

				var rollAccountNumberWithoutLeadingZerosAndGlobalDashes = theirData.RollAccountNumber.TrimStart('0').Replace("-","").Replace("*", "").Replace(".", "");
				if (rollAccountNumberWithoutLeadingZerosAndGlobalDashes != theirData.RollAccountNumber)
				{
					if (accountLookup.TryGetValue(rollAccountNumberWithoutLeadingZerosAndGlobalDashes, out var accountMatches))
					{
						if (accountMatches.Count == 1)
						{
							result.HowAccountsNumbersMatch = "Roll Account Number without leading zeros or dashes or asterisks or dots matched to account number without leading zeros";
							Map(theirData, accountMatches.First(), result, keepDeleteCategories);
							yield return result;
							continue;
						}
						var matchingAccountNumbers = accountMatches.Select(x=> x.AccountNumber).Join(" ");
						result.MultipleMatchesDetails.Add($"Roll Account Number {theirData.RollAccountNumber} matches multiple accounts ( {matchingAccountNumbers} ) when attempting to match without leading zeros or dashes or asterisks or dots to account number without leading zeros");
					}
				}

				//  Look for the serial number from the lien file in the tax roll legal description. 
				var checkSerial = !string.IsNullOrEmpty(theirData.SerialNumber) &&
                                  theirData.SerialNumber.Length >= 6 && 
				                  (theirData.SerialNumber.Any(char.IsLetter) || theirData.SerialNumber.Any(x => x != '9'));
				if (checkSerial)
				{
					var matches = accounts.Where(x => x.LegalDescription.Contains(theirData.SerialNumber)).ToList();
					if (matches.Count > 0)
					{
						if (matches.Count == 1)
						{
							result.HowAccountsNumbersMatch = "Serial number in the legal description";
							Map(theirData, matches.First(), result, keepDeleteCategories);
							yield return result;
							continue;
						}

						var matchingAccountNumbers = matches.Select(x => x.AccountNumber).Join(" ");
						result.MultipleMatchesDetails.Add($"Serial Number in multiple legal descriptions ({matchingAccountNumbers})");
					}
				}

				//  Match the roll account number without the first character (if it is a letter)
				// to the account number without leading zeros.

				{
					if (char.IsLetter(theirData.RollAccountNumber[0]))
					{
						var rollAccountNumberWithoutFirstCharacterThenLeadingZerosRemoved = theirData.RollAccountNumber.Substring(1).TrimStart('0');
						if (accountLookup.TryGetValue(rollAccountNumberWithoutFirstCharacterThenLeadingZerosRemoved, out var accountMatches))
						{
							if (accountMatches.Count == 1)
							{
								result.HowAccountsNumbersMatch = "Roll Account Number without the first character if it is a letter matched to account number without leading zeros";
								Map(theirData, accountMatches.First(), result, keepDeleteCategories);
								yield return result;
								continue;
							}
							var matchingAccountNumbers = accountMatches.Select(x => x.AccountNumber).Join(" ");
							result.MultipleMatchesDetails.Add($"Roll Account Number {theirData.RollAccountNumber} matches multiple accounts ({matchingAccountNumbers}) when attempting to match without first character if it is a letter to account number without leading zeros");
						}
					}
				}

				// Match the roll account number without leading zeros or dashes against the geo number
				// without leading zeros or dashes
				{
					if (geoLookup.TryGetValue(rollAccountNumberWithoutLeadingZerosAndGlobalDashes, out var accountMatches))
					{
						if (accountMatches.Count == 1)
						{
							result.HowAccountsNumbersMatch = "Roll Account Number without leading zeros or dashes or asterisks matched to geo number without leading zeros";
							Map(theirData, accountMatches.First(), result, keepDeleteCategories);
							yield return result;
							continue;
						}
						var matchingGeoNumbers = accountMatches.Select(x => x.GeoNumber).Join(" ");
						result.MultipleMatchesDetails.Add($"Roll Account Number {theirData.RollAccountNumber} matches multiple geo numbers ({matchingGeoNumbers}) when attempting to match without leading zeros or dashes or asterisks to geo number without leading zeros");
					}
				}

				// Match the roll account number without leading zeros or dashes against the geo number
				// without leading zeros or dashes after removing the last 6 digits (found in Lynn file)
				{
					if (geoLookupStripLastSixDigits.TryGetValue(rollAccountNumberWithoutLeadingZerosAndGlobalDashes, out var accountMatches))
					{
						if (accountMatches.Count == 1)
						{
							result.HowAccountsNumbersMatch = "Roll Account Number without leading zeros or dashes or asterisks matched to geo number without leading zeros or the last 6 digits";
							Map(theirData, accountMatches.First(), result, keepDeleteCategories);
							yield return result;
							continue;
						}
						var matchingGeoNumbers = accountMatches.Select(x => x.GeoNumber).Join(" ");
						result.MultipleMatchesDetails.Add($"Roll Account Number {theirData.RollAccountNumber} matches multiple geo numbers ({matchingGeoNumbers}) when attempting to match without leading zeros or dashes or asterisks to geo number without leading zeros or last 6 digits");
					}
				}

				result.KeepDeleteCategory = result.MultipleMatchesDetails.Any() ? MobileHomeLienKeepDeleteCategory.MultipleAccountMatches : MobileHomeLienKeepDeleteCategory.NotInImpact;
				yield return result;
			}
		}

		private void Map(TdhcaFileRecord theirData, IHaveSuitAccountAuditFields match, TdhcaResponseFileRecord result, IEnumerable<MobileHomeLienKeepDeleteCategory> keepDeleteCategories)
		{
			if (_responseCache.TryGetValue(match.Id, out var response))
			{
				result.KeepDeleteCategory = response.KeepDeleteCategory;
				result.DataloadAccountNumber = response.DataloadAccountNumber;
				result.JurisdictionCodeAndName = response.JurisdictionCodeAndName;
				result.Holds = response.Holds;
				result.BankruptcyCaseNumber = response.BankruptcyCaseNumber;
				result.ActiveSuitCauseNumber = response.ActiveSuitCauseNumber;
				result.ActiveSuitJudgmentDate = response.ActiveSuitJudgmentDate;
				result.AccountTaxOfficeCauseNumber = response.AccountTaxOfficeCauseNumber;
				result.AccountTaxOfficeJudgmentDate = response.AccountTaxOfficeJudgmentDate;
				result.AccountMvbaCauseNumber = response.AccountMvbaCauseNumber;
				result.AccountMvbaJudgmentDate = response.AccountMvbaJudgmentDate;
				result.Comments = response.Comments;
				return;
			}

			var account = _ravenDbRepository.Get<EnterprisePropertyAccount>(match.Id);
            // ReSharper disable once PossibleNullReferenceException
            result.DataloadAccountNumber = account.AccountNumber; // throws if missing
			result.Holds = account.Holds.Select(x => _mediator.TryGetHold(x.HoldKey)?.Name).Where(x => !string.IsNullOrEmpty(x)).Distinct().Join(", ");
			result.BankruptcyCaseNumber = account.GetBankruptcyCaseNumber();
			if (!IEnumerableTExtensions.IsNullOrEmpty(result.BankruptcyCaseNumber))
			{
				var bankruptcyOnlyInDataload = !string.IsNullOrEmpty(account.ClientBankruptcyCaseNumber) && string.IsNullOrEmpty(account.MvbaBankruptcyCaseNumber);
				if (bankruptcyOnlyInDataload)
				{
					result.Comments.Add($"Account bankruptcy number {account.ClientBankruptcyCaseNumber} is coming from the client");
				}
			}
			var matchingTaxRecord = account.TaxRecords.FirstOrDefault(x => x.TaxYear == theirData.TaxYear);
			var lienTaxRecordDelinquencyDate = matchingTaxRecord?.DelinquencyDate;

			result.TaxesPaid = matchingTaxRecord is null;

			if (!result.TaxesPaid)
			{
				var currentSuit = _mediator.Send(new GetCurrentActiveSuitForEnterprisePropertyAccount.Request(account.EnterprisePropertyAccountId, account.MvbaSuitCauseNumber, lienTaxRecordDelinquencyDate)).Result;
				var localAccountMvbaSuit = GetSuitInformationBasedOnJudgmentDate("Account MVBA", account.MvbaSuitCauseNumber, account.MvbaJudgmentDate, matchingTaxRecord?.DelinquencyDate);
				var localAccountClientSuit = GetSuitInformationBasedOnJudgmentDate("Account Client", account.ClientSuitCauseNumber, account.ClientJudgmentDate, matchingTaxRecord?.DelinquencyDate);
				PopulateCauseNumbersAndJudgmentDates(result, localAccountClientSuit, localAccountMvbaSuit, currentSuit, account.SuitInformationSource);
			}

			result.KeepDeleteCategory = keepDeleteCategories.First(x=>x.IsMatch(result));
			_responseCache.Add(match.Id, result);
		}

		private static SuitInformation GetSuitInformationBasedOnJudgmentDate(string source, string causeNumber, DateTime? judgmentDate, DateTime? delinquencyDate)
		{
			var result = new SuitInformation();

			var judgmentDateInLocalTimeZone = judgmentDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC();
			var delinquencyDateInLocalTimeZone = delinquencyDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC();

			if (judgmentDateInLocalTimeZone.HasValue)
			{
				if (judgmentDateInLocalTimeZone >= delinquencyDateInLocalTimeZone)
				{
					result.CauseNumber = causeNumber;
					result.JudgmentDate = judgmentDateInLocalTimeZone;
				}
				else
				{
					result.Comment = $"{source} suit information shows a judgment, but the judgment date is before the tax lien year";
				}
			}
			else
			{
				result.CauseNumber = causeNumber;
			}

			return result;
		}

		public static bool StringsMatchWithoutPunctuation(string first, string second)
		{
			var firstStringWithoutPunctuation = first is null ? string.Empty : new string(first.Where(char.IsLetterOrDigit).ToArray());
			var secondStringWithoutPunctuation = second is null ? string.Empty : new string(second.Where(char.IsLetterOrDigit).ToArray());
			return firstStringWithoutPunctuation == secondStringWithoutPunctuation;
		}

		public static void PopulateCauseNumbersAndJudgmentDates(IHaveSuitAuditFields result, SuitInformation accountClientSuit, SuitInformation accountMvbaSuit, SuitInformation currentSuit, string suitInformationSource)
		{
			if (accountClientSuit is null)
			{
				accountClientSuit = new SuitInformation();
			}

			result.ActiveSuitCauseNumber = currentSuit.CauseNumber;
			result.ActiveSuitJudgmentDate = currentSuit.JudgmentDate?.ToString("M/d/yyyy");

			var mvbaCauseNumberMatches = true;

			if (!StringsMatchWithoutPunctuation(currentSuit.CauseNumber, accountMvbaSuit.CauseNumber))
			{
				mvbaCauseNumberMatches = false;
				result.AccountTaxOfficeCauseNumber = accountClientSuit.CauseNumber;
				result.AccountMvbaCauseNumber = accountMvbaSuit.CauseNumber;
				if (string.IsNullOrEmpty(currentSuit.CauseNumber))
				{
					result.Comments.Add("No current suit cause number, but there is an account MVBA cause number");
				}
				else if (string.IsNullOrEmpty(accountMvbaSuit.CauseNumber))
				{
					result.Comments.Add("There is a current suit cause number, but no account MVBA cause number");
				}
				else
				{
					result.Comments.Add("Current suit cause number different than account MVBA suit cause number");
				}
			}

			if ((currentSuit.JudgmentDate.HasValue || accountMvbaSuit.JudgmentDate.HasValue) && currentSuit.JudgmentDate != accountMvbaSuit.JudgmentDate)
			{
				var judgmentDateOutput = currentSuit.JudgmentDate.HasValue ? currentSuit.JudgmentDate.Value.ToString("M/d/yyyy") : "blank";
				var mvbaJudgmentDateOutput = accountMvbaSuit.JudgmentDate.HasValue ? accountMvbaSuit.JudgmentDate.Value.ToString("M/d/yyyy") : "blank";
				if (judgmentDateOutput != mvbaJudgmentDateOutput) // don't show dates different only by time (should only happen with bad data).
				{
					result.AccountMvbaJudgmentDate = accountMvbaSuit.JudgmentDate?.ToString("M/d/yyyy");
					if (mvbaCauseNumberMatches)
					{
						if (!currentSuit.JudgmentDate.HasValue)
						{
							result.Comments.Add("No current suit judgment date, but there is an account MVBA judgment date");
						}
						else if (!accountMvbaSuit.JudgmentDate.HasValue)
						{
							result.Comments.Add("There is a current suit judgment date, but no account MVBA judgment date");
						}
						else
						{
							result.Comments.Add("Current suit judgment date different than account MVBA judgment date");
						}
					}
				}
			}

			// Only applicable if we get suit information from the client.
			if (!string.IsNullOrEmpty(accountClientSuit.CauseNumber))
			{
				if (!StringsMatchWithoutPunctuation(currentSuit.CauseNumber, accountClientSuit.CauseNumber))
				{
					result.AccountTaxOfficeCauseNumber = accountClientSuit.CauseNumber;
					if (suitInformationSource == InformationSource.TaxOfficeKey)
					{
						result.Comments.Add("Account suit cause number is coming from the client");
					}

					result.AccountTaxOfficeJudgmentDate = accountClientSuit.JudgmentDate?.ToString("M/d/yyyy");
					result.Comments.Add(string.IsNullOrEmpty(currentSuit.CauseNumber) ? "No current suit cause number, but there is an account client cause number" : "Current suit cause number different than account client cause number");
				}
			}

			// Only applicable if we get suit information from the client.
			if (accountClientSuit.JudgmentDate.HasValue)
			{
				// don't show dates different only by time (should only happen with bad data).
				if (!currentSuit.JudgmentDate.HasValue || currentSuit.JudgmentDate.Value.Date != accountClientSuit.JudgmentDate.Value.Date)
				{
					result.AccountTaxOfficeJudgmentDate = accountClientSuit.JudgmentDate?.ToString("M/d/yyyy");
					result.Comments.Add(!currentSuit.JudgmentDate.HasValue ? "No current suit judgment date, but there is an account client judgment date" : "Current suit judgment date different than account client judgment date");
				}
			}

			if (!string.IsNullOrEmpty(accountMvbaSuit.Comment))
			{
				result.Comments.Add(accountMvbaSuit.Comment);
			}

			if (!string.IsNullOrEmpty(accountClientSuit.Comment))
			{
				result.Comments.Add(accountClientSuit.Comment);
			}

			// Add the comment for the current suit at the end of the comments
			if (!(currentSuit.Comment is null))
			{
				result.Comments.Add(currentSuit.Comment);
			}
		}
	}



}