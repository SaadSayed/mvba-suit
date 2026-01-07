using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore.Services;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.EnterpriseData
{
	[UsedImplicitly]
	public sealed class FilterDataloadAccounts : RequestHandler<FilterDataloadAccounts.Request, IEnumerable<PropertyAccount>>
	{
        private static readonly ILog messageProcessorLogger = LogManager.GetLogger(ChatMessageProcessorAppender.ConfigLabel);

        private static readonly ILog dataloadLogger = LogManager.GetLogger(ChatDataLoadsAppender.ConfigLabel);
		private const string DebugOutputDir = @"C:\temp\logs";
		public const string DataloadLastAccountOfLastSet = "**last account of last set**";

		private readonly IMediator _mediator;
		private readonly IRavenDbRepository _ravenDbRepository;
		private readonly IFileSystemService _fileSystemService;

		[DebuggerStepThrough]
		public FilterDataloadAccounts(
			IMediator mediator,
			IRavenDbRepository ravenDbRepository,
			IFileSystemService fileSystemService)
		{
			_mediator = mediator;
			_ravenDbRepository = ravenDbRepository;
			_fileSystemService = fileSystemService;
		}

		[DebuggerStepThrough]
		public sealed class Request : IRequest<IEnumerable<PropertyAccount>>
		{
			public bool IsPrimaryDataLoad { get; }
			public Dictionary<string, PropertyAccountHashIndexRow> Existing { get; }
			public bool Debug { get; }
			public string JurisdictionKey { get; }
			public IEnumerable<PropertyAccount> Accounts { get; }
			public bool IsFromImpact { get; }
			public HashSet<string> AccountsInSuitOrBankruptcy { get; }

			public Request(bool isPrimaryDataLoad, Dictionary<string, PropertyAccountHashIndexRow> existing, bool debug, string jurisdictionKey, IEnumerable<PropertyAccount> accounts, bool isFromImpact, HashSet<string> accountsInSuitOrBankruptcy)
			{
				IsPrimaryDataLoad = isPrimaryDataLoad;
				Existing = existing;
				Debug = debug;
				JurisdictionKey = jurisdictionKey;
				Accounts = accounts;
				IsFromImpact = isFromImpact;
				AccountsInSuitOrBankruptcy = accountsInSuitOrBankruptcy;
			}
		}

		private IEnumerable<PropertyAccount> FilterAccounts(bool isPrimaryDataLoad, Dictionary<string, PropertyAccountHashIndexRow> existing, bool debug, string jurisdictionKey, IEnumerable<PropertyAccount> accounts, bool dataloadIsFromImpact, HashSet<string> accountsInSuitOrBankruptcy)
		{
			if (debug && !_fileSystemService.DirectoryExists(DebugOutputDir))
			{
				_fileSystemService.CreateDirectory(DebugOutputDir);
			}

			var jurisdiction = _mediator.GetJurisdiction(jurisdictionKey);
			foreach (var subjurisdiction in jurisdiction.Subjurisdictions)
            {
                _ = subjurisdiction.SubjurisdictionCollectionFees.ToList();
            }
			var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
			subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);
			var currentTaxCalculationDate = _mediator.CurrentTaxCalculationDate();
			var nextTaxCalculationDate = currentTaxCalculationDate.NextMonth;
			var userCache = _mediator.CreateUserCache();
			var seen = new HashSet<string>();
			Common.Messaging.SuitSystem.Messages.DataLoad primaryDataload = null;

			var accountsInBatches = isPrimaryDataLoad ? GetAccountsInBatches() : new HashSet<string>();
			var statistics = new DataloadStatistics();
			var totalCount = 0;
			foreach (var account in accounts)
			{
				if (!account.TaxRecords.Any())
				{
					if (!isPrimaryDataLoad)
					{
						continue; // don't store zero-due accounts in one-off dataloads
					}

					statistics.ZeroTaxes++;
				}

				totalCount++;
				if (primaryDataload is null && !(account.PrimaryDataLoad is null))
				{
					primaryDataload = account.PrimaryDataLoad;
				}

				seen.Add(account.AccountNumber);
				if (isPrimaryDataLoad)
				{
					account.OneOffDataLoad = null;
				}
				else
				{
					account.OneOffDataLoad = account.PrimaryDataLoad;
					account.PrimaryDataLoad = null;
				}

				_mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(account, currentTaxCalculationDate, subjurisdictionCache)).Wait();
				_mediator.Send(new UpdateTaxRecordNextTotalDues.Request(account, nextTaxCalculationDate, subjurisdictionCache)).Wait();

				if (account.TaxRecords.Count > 0)
				{
					account.TaxRecords = FilterAccountTaxRecords(account.TaxRecords);
				}

				if (account.History.Count > 0)
				{
					account.History.ForEach(x => x.Migrate(userCache));
				}

				if (!(account.TaxRollOwner?.Address is null) && !(primaryDataload is null))
				{
					account.TaxRollOwner.Address.AddressAddDate = primaryDataload.FileDate;
				}

				if (!existing.ContainsKey(account.AccountNumber))
				{
					account.MessageAction = MessageAction.Added;
					statistics.Added++;
					yield return account;
					continue;
				}

				var fromRaven = isPrimaryDataLoad 
                    ? (IHaveAccountHashes)_mediator.TryGetEnterprisePropertyAccount(account.EnterprisePropertyAccountId) 
                    : _ravenDbRepository.Get<OneOffEnterprisePropertyAccount>(account.EnterprisePropertyAccountId);
				if (dataloadIsFromImpact)
				{
					CopyFieldsToPreserveFromRavenDb(account, fromRaven, isPrimaryDataLoad);
				}

				PreserveTaxRollOwnerAddress(account, fromRaven, isPrimaryDataLoad, primaryDataload?.FileDate??currentTaxCalculationDate.Date, currentTaxCalculationDate.Date);

                if (fromRaven.Hash != account.Hash ||
				    fromRaven.HistoryHash != account.HistoryHash ||
				    fromRaven.HoldsHash != account.HoldHash ||
                    ((IHaveAccountData)fromRaven).CurrentOwner?.Address?.EffectiveDate != account.TaxRollOwner?.Address?.EffectiveDate || // not included in Address hash
                    ((IHaveAccountData)fromRaven).CurrentOwner?.Address?.ReturnDate != account.TaxRollOwner?.Address?.ReturnDate || // not included in Address hash
                    ((IHaveAccountData)fromRaven).CurrentOwner?.Address?.ReturnType != account.TaxRollOwner?.Address?.ReturnType)   // not included in Address hash
                {
					account.MessageAction = MessageAction.Changed;
					statistics.Changed++;
					if (isPrimaryDataLoad)
					{
						var enterprisePropertyAccount = (EnterprisePropertyAccount)fromRaven;
						var epaFields = enterprisePropertyAccount.GetHashFieldValuesInOrder().ToDictionary(x=>x.Item1);
						var accountFields = account.GetHashFieldValuesInOrder().ToDictionary(x=>x.Item1, x=>x);
						var added = accountFields.Keys.Where(x => !epaFields.ContainsKey(x)).Select(x=>"Added: "+x).OrderBy(x=>x).ToList();
						var removed = epaFields.Keys.Where(x => !accountFields.ContainsKey(x)).Select(x=>"Removed: "+x).OrderBy(x=>x).ToList();
						var changed = accountFields.Keys.Where(x => epaFields.ContainsKey(x)).Where(x => accountFields[x].Item3 != epaFields[x].Item3).Select(x=>"Changed: "+x+" from "+epaFields[x].Item3+" to "+accountFields[x].Item3).OrderBy(x=>x).ToList();
						if (fromRaven.HoldsHash != account.HoldHash)
						{
							changed.Add("Holds changed");
						}

						if (fromRaven.HistoryHash != account.HistoryHash)
						{
							changed.Add("History changed");
						}
						account.ChangedFields = added.Concat(removed).Concat(changed).ToList();
					}

					if (!dataloadIsFromImpact) // it is from enterprise
					{
						if (isPrimaryDataLoad)
						{
							var enterprisePropertyAccount = (EnterprisePropertyAccount)fromRaven;
							ClearMvbaOwnerWhenTaxOfficeAddressChanges(account, enterprisePropertyAccount);
						}
						else
						{
							var oneOffEnterprisePropertyAccount = (OneOffEnterprisePropertyAccount)fromRaven;
							ClearMvbaOwnerWhenTaxOfficeAddressChanges(account, oneOffEnterprisePropertyAccount);
						}
					}

					UpdateHolds(account, fromRaven, x=> isPrimaryDataLoad 
                        ? _ravenDbRepository.Get<EnterprisePropertyAccount>(x)?.Holds
                        : _ravenDbRepository.Get<OneOffEnterprisePropertyAccount>(x)?.Holds);
					yield return account;
					continue;
				}

				statistics.Unchanged++;
				account.MessageAction = MessageAction.Unchanged;
				yield return account;
			}

			foreach (var removedAccountNumber in existing.Keys.Except(seen))
			{
				totalCount++;
				if (isPrimaryDataLoad)
				{
					var existingAccount = _ravenDbRepository.Get<EnterprisePropertyAccount>(new EnterprisePropertyAccountId(jurisdictionKey, removedAccountNumber).ToString());

					var (preserveIt, preservedDueTo) = AccountShouldBePreserved(existingAccount, accountsInBatches, accountsInSuitOrBankruptcy);
					if (preserveIt)
					{
						if (existingAccount.TaxRecords.Any())
						{
							statistics.PreservedHadTaxRecords++;
						}

						var propertyAccount = existingAccount.MapTo<PropertyAccount>(x => x.TaxRecords);
						if (propertyAccount.PrimaryDataLoad is null)
						{
							propertyAccount.PrimaryDataLoad = primaryDataload;
						}

						propertyAccount.JurisdictionKey = jurisdiction.Key;
						propertyAccount.MessageAction = existingAccount.TaxRecords.Any() || string.IsNullOrEmpty(existingAccount.PreservedDueTo) || existingAccount.DateRemovedByClient is null ? MessageAction.PreservedUpdate : MessageAction.PreservedNoUpdate;
						propertyAccount.PreservedDueTo = preservedDueTo;
						statistics.Preserved++;
						yield return propertyAccount;
						continue;
					}
				}

				statistics.Removed++;
				var removedAccount = new PropertyAccount
				{
					AccountNumber = removedAccountNumber,
					JurisdictionKey = jurisdiction.Key,
					MessageAction = MessageAction.Removed
				};
				if (isPrimaryDataLoad)
				{
					removedAccount.PrimaryDataLoad = primaryDataload;
				}
				else
				{
					removedAccount.OneOffDataLoad = primaryDataload;
				}
				yield return removedAccount;
			}

			var message = "Converting data load ";
			if (!(primaryDataload is null))
			{
				message += primaryDataload.DataLoadFileName + " from " + primaryDataload.FileDate.ToString("MM/dd/yyyy") + " for " + jurisdiction.ContractSortName;
			}
			else
			{
				message += "for " + jurisdictionKey;
			}

			var lastMessageMarker = new PropertyAccount
			{
				MessageAction = DataloadLastAccountOfLastSet,
				JurisdictionKey = jurisdictionKey
			};
			if (isPrimaryDataLoad)
			{
				lastMessageMarker.PrimaryDataLoad = primaryDataload;
			}
			else
			{
				lastMessageMarker.OneOffDataLoad = primaryDataload;
			}
			yield return lastMessageMarker;

			message += ": " + totalCount.ToString("N0") + " accounts in the file. " + statistics + ".";
			dataloadLogger.Info(message);
		}

		public static List<TaxRecord> FilterAccountTaxRecords(IList<TaxRecord> taxRecords)
		{
			return taxRecords
				.Where(x=>!x.IsCanceled())
				.Where(x=>!x.IsPaid())
				.OrderBy(x => x.TaxYear)
				.ThenBy(x => x.SubjurisdictionKey)
				.ToList();
		}

		public static void PreserveTaxRollOwnerAddress(PropertyAccount account, IHaveAccountHashes fromRaven, bool isPrimaryDataLoad, DateTime dataloadDate, DateTime currentDateTime)
		{
            Owner currentTaxRollOwner;
            List<PropertyAccountHistory> currentHistory;
			if (isPrimaryDataLoad)
			{
				var enterprisePropertyAccount = (EnterprisePropertyAccount)fromRaven;
				currentTaxRollOwner = enterprisePropertyAccount.TaxRollOwner;
                currentHistory = enterprisePropertyAccount.History;
            }
			else
			{
				var oneOffEnterprisePropertyAccount = (OneOffEnterprisePropertyAccount)fromRaven;
				currentTaxRollOwner = oneOffEnterprisePropertyAccount.TaxRollOwner;
                currentHistory = oneOffEnterprisePropertyAccount.History;
			}

            if (account.TaxRollOwner.Address is null)
			{
				return;
			}

			if (!account.TaxRollOwner.Address.AddressAddDate.HasValue)
			{
				account.TaxRollOwner.Address.AddressAddDate = dataloadDate;
			}

			if (currentTaxRollOwner.Address is null)
			{
				return;
			}

			if (!account.TaxRollOwner.Equals(currentTaxRollOwner))
			{
                account.History.Add(new PropertyAccountHistory
				{
					CreateDate = currentDateTime.ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					EventDate = dataloadDate,
					User = Common.Messaging.Constants.DataloadUserLoginName,
					TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
					Description = "Address updated by tax office.",
					OwnerDetails = currentTaxRollOwner
				});
				return;
			}

			if (currentTaxRollOwner.Address.AddressAddDate.HasValue)
			{
				account.TaxRollOwner.Address.AddressAddDate = currentTaxRollOwner.Address.AddressAddDate;
			}

            // address is "the same" but .Equals comparison intentionally does not include effective date and return date
			account.TaxRollOwner.Address.EffectiveDate = currentTaxRollOwner.Address.EffectiveDate;
			if (currentTaxRollOwner.Address.ReturnDate.HasValue)
            {
                if (account.TaxRollOwner.Address.ReturnDate.HasValue)
                {
                    account.TaxRollOwner.Address.ReturnDate = currentTaxRollOwner.Address.ReturnDate; // use the oldest return date
                    account.TaxRollOwner.Address.ReturnType = null; // marked as returned in client file
                    account.TaxRollOwner.Address.ReturnedByLoginName = null;
                }
                // address is the same and there is a return date in ravendb but not on the incoming account, see if we should keep it
                else if (KeepReturnDate(currentHistory, account.TaxRollOwner.Address, currentTaxRollOwner.Address.ReturnType))
                {
                    account.TaxRollOwner.Address.ReturnDate = currentTaxRollOwner.Address.ReturnDate;
                    account.TaxRollOwner.Address.ReturnType = currentTaxRollOwner.Address.ReturnType; 
                    account.TaxRollOwner.Address.ReturnedByLoginName = currentTaxRollOwner.Address.ReturnedByLoginName;
                }
                else
                {
                    account.TaxRollOwner.Address.ReturnDate = null;
                    account.TaxRollOwner.Address.ReturnType = null;
                    account.TaxRollOwner.Address.ReturnedByLoginName = null;
                    // adding a history entry will cause history to differ and account to be marked changed
                    account.History.Add(new PropertyAccountHistory
                    {
                        CreateDate = currentDateTime.ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                        EventDate = dataloadDate,
                        User = Common.Messaging.Constants.DataloadUserLoginName,
                        TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
                        Description = PropertyAccountHistory.MailReturnRemovedForMessage,
                        OwnerDetails = currentTaxRollOwner
                    });
                }
            }
		}

        public static bool KeepReturnDate(IReadOnlyList<PropertyAccountHistory> currentHistory, Address dataloadAddress, string ravenAddressReturnType, bool requireAnyCreatedByUser=true)
        {
            if (dataloadAddress is null)
            {
                return false; // no owner address so drop the return flag -- shouldn't happen
            }

            if (string.IsNullOrEmpty(dataloadAddress.Street) || 
                string.IsNullOrEmpty(dataloadAddress.City) || 
                string.IsNullOrEmpty(dataloadAddress.State) || 
                string.IsNullOrEmpty(dataloadAddress.ZipCode))
            {
                return true; // per Aeridy: incomplete address, keep it
            }

            if (!requireAnyCreatedByUser && ravenAddressReturnType == "manual")
            {
                // only run for ravendb updater
                return true; // keep manual returns for current address
            }

            if (currentHistory is null || currentHistory.Count == 0)
            {
                return false; // no history, drop it
            }

            var mailReturnHistory = currentHistory
                .Where(x => x.Description?.Contains("Mail returned for:") ?? false)
                .ToList();
            if (!mailReturnHistory.Any())
            {
                return false; // no return-mail history, drop it
            }

            var hasAddress = mailReturnHistory
                    .Where(x => x.Description?.IndexOf(dataloadAddress.Street ?? "", StringComparison.CurrentCultureIgnoreCase) != -1 ||
                                (x.OwnerDetails?.Address?.Street?.Equals(dataloadAddress.Street, StringComparison.CurrentCultureIgnoreCase) ?? false))
                    .ToList();
            if (!hasAddress.Any())
            {
                // no return-mail history entries that mention the current address street, drop it
                return false;
            }

            if (!requireAnyCreatedByUser)
            {
                // for the ravendb updater there is no incoming account,
                // so since the address shows up in any return history item we don't require a user to have done it
                return true;
            }

            // but for a dataload, we only keep the return at this point if it was created by a user b/c we know the incoming account doesn't have a return
            var notCreatedByDataloadUser = hasAddress
                .Where(x => x.OwnerDetails?.Address?.ReturnedByLoginName != Common.Messaging.Constants.DataloadUserLoginName)
                .ToList();
            if (notCreatedByDataloadUser.Any())
            {
                return true; // some user added it, keep it
            }

            return false;
        }

        public static void CopyFieldsToPreserveFromRavenDb(PropertyAccount account, IHaveAccountHashes fromRaven, bool isPrimaryDataLoad)
        {
            
			List<PropertyAccountHold> newHoldsBefore;
			List<PropertyAccountHistory> newHistoryBefore;
			DateTime fileDate;
			IHaveMvbaAndClientFields enterpriseAccount;
			if (isPrimaryDataLoad)
			{
				var enterprisePropertyAccount = (EnterprisePropertyAccount)fromRaven;
				enterpriseAccount = enterprisePropertyAccount;
				newHoldsBefore = account.Holds;
				newHistoryBefore = account.History;
				// ReSharper disable once PossibleNullReferenceException
				fileDate = account.PrimaryDataLoad.FileDate;
                account.DateAdded = enterprisePropertyAccount.DateAdded;
            }
			else
			{
				var oneOffEnterprisePropertyAccount = (OneOffEnterprisePropertyAccount)fromRaven;
				enterpriseAccount = oneOffEnterprisePropertyAccount;
				newHoldsBefore = account.Holds;
				newHistoryBefore = account.History;
				// ReSharper disable once PossibleNullReferenceException
				fileDate = account.OneOffDataLoad.FileDate;
                account.DateAdded = oneOffEnterprisePropertyAccount.DateAdded;
            }

			PopulateMvbaAndClientFieldsFromExistingObject(account, enterpriseAccount, false, true);

			if (account.Holds.Any())
			{
				var clientHoldKeys = newHoldsBefore.Select(x => x.HoldKey).ToHashSet();
				account.Holds.RemoveAll(x=>!clientHoldKeys.Contains(x.HoldKey) && 
				                           x.AlteringUser == Common.Messaging.Constants.DataloadUserLoginName);
			}

			if (newHoldsBefore.Any())
			{
				foreach (var hold in newHoldsBefore)
				{
					var existingSameHoldType = account.Holds.Where(x => x.HoldKey == hold.HoldKey).ToList();
					if (!existingSameHoldType.Any())
					{
						hold.AlteringUser = Common.Messaging.Constants.DataloadUserLoginName;
						hold.Date = fileDate;
						account.Holds.Add(hold);
						continue;
					}
					foreach (var existingHold in existingSameHoldType.Where(existingHold => existingHold.AlteringUser != Common.Messaging.Constants.DataloadUserLoginName))
					{
						// came from MVBA, change source but leave original date
						account.Holds.Remove(existingHold);
						var modifiedHold = existingHold.MapTo<PropertyAccountHold>();
						modifiedHold.AlteringUser = Common.Messaging.Constants.DataloadUserLoginName;
						account.Holds.Add(modifiedHold);
					}
				}
			}

			if (newHistoryBefore.Any())
			{
                foreach (var history in newHistoryBefore)
				{
					if (history.User is null)
					{
						history.User = Common.Messaging.Constants.DataloadUserLoginName;
					}

					if (!history.EventDate.HasValue)
					{
						history.EventDate = fileDate;
					}

                    if (account.History.Any(x=>x.TypeCode == PropertyAccountHistoryType.AddressHistory.Description))
                    {
                        var mostRecentItem = account.History.OrderByDescending(x => x.CreateDate).First(x=>x.TypeCode == PropertyAccountHistoryType.AddressHistory.Description);
                        if (mostRecentItem.OwnerDetails?.Hash == history.OwnerDetails?.Hash &&
                            mostRecentItem.Description == history.Description)
                        {
                            continue;
                        }
                    }
					account.History.Add(history);
				}
			}

            if (account.History.Count > 0)
			{
				CleanAddressHistory(account);
				CleanTaxOfficeCommentHistory(account);
			}
		}

		public static void CleanTaxOfficeCommentHistory(PropertyAccount account)
		{
			var commentHistory = account.History
				.Where(x => x.TypeCode == PropertyAccountHistoryType.DataLoad.Description || x.TypeCode == PropertyAccountHistoryType.TaxOfficeComment.Description)
				.OrderBy(x => x.CreateDate)
				.ToList();

			if (commentHistory.Count == 0)
			{
				return;
			}

			foreach (var item in commentHistory)
			{
				item.TypeCode = PropertyAccountHistoryType.TaxOfficeComment.Description;
			}

			if (commentHistory.Count < 2)
			{
				return;
			}

			var toKeep = new List<PropertyAccountHistory> { commentHistory.First() };
			foreach (var item in commentHistory.Skip(1))
			{
				var last = toKeep.Last();
				if (item.Description != last.Description)
				{
					toKeep.Add(item);
				}
			}

			if (toKeep.Count == commentHistory.Count)
			{
				return;
			}

			toKeep.AddRange(account.History.Where(x => x.TypeCode != PropertyAccountHistoryType.TaxOfficeComment.Description));
			account.History = toKeep.OrderBy(x => x.CreateDate).ToList();
		}
		public static void CleanAddressHistory(PropertyAccount account)
		{
			var addressHistory = account.History
				.Where(x => x.TypeCode == PropertyAccountHistoryType.AddressHistory.Description)
				.OrderBy(x => x.CreateDate)
				.ToList();

			if (addressHistory.Count < 2)
			{
				return;
			}

			var toKeep = new List<PropertyAccountHistory> { addressHistory.First() };
			foreach (var item in addressHistory.Skip(1))
			{
				var last = toKeep.Last();
				if (item.Hash != last.Hash)
				{
					toKeep.Add(item);
					continue;
				}

				if (item.OwnerDetails is null != last.OwnerDetails is null)
				{
					toKeep.Add(item);
					continue;
				}

				if (item.OwnerDetails is null)
				{
					continue;
				}

				// ReSharper disable once PossibleNullReferenceException
				if (item.OwnerDetails.Hash != last.OwnerDetails.Hash)
				{
					toKeep.Add(item);
				}
			}

			if (toKeep.Count == addressHistory.Count)
			{
				return;
			}

			toKeep.AddRange(account.History.Where(x => x.TypeCode != PropertyAccountHistoryType.AddressHistory.Description));
			account.History = toKeep.OrderBy(x => x.CreateDate).ToList();
		}

		public static void PopulateMvbaAndClientFieldsFromExistingObject(ICanChangeMvbaAndClientFields dest, IHaveMvbaAndClientFields source, bool overwriteDestClientData, bool overwriteDestMvbaData)
		{
			dest.History = source.History.ToList(); // new list, otherwise additions change both
			dest.Holds = source.Holds.ToList();  // new list, otherwise additions change both

			if (overwriteDestClientData)
			{
                dest.SetSuitCauseNumber(source.ClientSuitCauseNumber, InformationSource.TaxOffice);
                dest.SetBankruptcyCaseNumber(source.ClientBankruptcyCaseNumber, InformationSource.TaxOffice);
                dest.SetJudgmentDate(source.ClientJudgmentDate, InformationSource.TaxOffice);
                dest.SetSitusAddress(source.ClientSitusAddress, InformationSource.TaxOffice);
			}

			if (overwriteDestMvbaData)
			{
				// preserve the mvba version IFF the source is Mvba - a null value has meaning
				if (source.BankruptcyInformationSource == InformationSource.MvbaKey)
				{
                    messageProcessorLogger.Info("PopulateMvbaAndClientFieldsFromExistingObject updated MvbaBankruptcyCaseNumber on account " + dest.EnterprisePropertyAccountId + " to " + source.MvbaBankruptcyCaseNumber);
					dest.SetBankruptcyCaseNumber(source.MvbaBankruptcyCaseNumber, InformationSource.MVBA);
				}

				if (source.SuitInformationSource == InformationSource.MvbaKey)
				{
                    messageProcessorLogger.Info("PopulateMvbaAndClientFieldsFromExistingObject updated MvbaSuitCauseNumber on account " + dest.EnterprisePropertyAccountId + " to " + source.MvbaSuitCauseNumber);
					dest.SetSuitCauseNumber(source.MvbaSuitCauseNumber, InformationSource.MVBA);
                    messageProcessorLogger.Info("PopulateMvbaAndClientFieldsFromExistingObject updated MvbaJudgmentDate on account " + dest.EnterprisePropertyAccountId + " to " + source.MvbaJudgmentDate);
					dest.SetJudgmentDate(source.MvbaJudgmentDate, InformationSource.MVBA);
				}

				if (source.SitusAddressSource == InformationSource.MvbaKey)
				{
                    messageProcessorLogger.Info("PopulateMvbaAndClientFieldsFromExistingObject updated MvbaSitusAddress on account " + dest.EnterprisePropertyAccountId + " to " + (source.MvbaSitusAddress?.Street ?? "") + " " + (source.MvbaSitusAddress?.City ?? ""));
					dest.SetSitusAddress(source.MvbaSitusAddress, InformationSource.MVBA);
				}
			}

			if (dest.TaxRollOwner?.Equals(source.TaxRollOwner) == true)
			{
				if (overwriteDestClientData)
				{
					if (!(dest.TaxRollOwner.Address is null) && !(source.TaxRollOwner.Address is null))
					{
						dest.TaxRollOwner.Address.EffectiveDate = source.TaxRollOwner.Address.EffectiveDate;
						dest.TaxRollOwner.Address.ReturnDate = source.TaxRollOwner.Address.ReturnDate;
					}
				}

				if (overwriteDestMvbaData)
				{
					dest.MvbaOwner = source.MvbaOwner;
				}
			}
			else if (dest.TaxRollOwner is null)
			{
				if (overwriteDestMvbaData)
				{
					dest.TaxRollOwner = new Owner();
					dest.MvbaOwner = source.MvbaOwner;
				}
			}
			if (dest.TaxRollOwner?.Address?.IsValid == false)
			{
				if (overwriteDestMvbaData)
				{
					// preserve our address, if any, when the client address is invalid
					dest.MvbaOwner = source.MvbaOwner;
				}
			}
		}

		private HashSet<string> GetAccountsInBatches()
		{
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = session.Query<RavenBatch, BatchSearchIndex>();

				return session.GetAllFrom(query).SelectMany(x => x.EnterprisePropertyAccountIds).ToHashSet();
			}
		}

		private static void ClearMvbaOwnerWhenTaxOfficeAddressChanges(ICanChangeMvbaAndClientFields account, IHaveMvbaAndClientFields existingAccount)
		{
			if (!(account.TaxRollOwner is null) && !(account.MvbaOwner is null) && existingAccount.TaxRollOwner.Hash != account.TaxRollOwner.Hash)
			{
				// when the tax office address changes drop any existing mvba address  bugz: 46799
				account.MvbaOwner = null;
			}
		}

		public static Tuple<bool, string> AccountShouldBePreserved(IHavePreservableFields existingAccount, HashSet<string> accountsInBatches, HashSet<string> accountsInSuitOrBankruptcy)
		{
			if (accountsInBatches.Contains(existingAccount.EnterprisePropertyAccountId))
			{
				return new Tuple<bool, string>(true, "Is in a batch");
			}

			if (accountsInSuitOrBankruptcy.Contains(existingAccount.AccountNumber.ToUpper()))
			{
				return new Tuple<bool, string>(true, "Is in Suit Tract or Bankruptcy Tract");
			}
			
			if (!(existingAccount.SuitInformationSource is null) && 
			    !InformationSource.IsTaxOffice(existingAccount.SuitInformationSource) &&
			    !string.IsNullOrEmpty(existingAccount.MvbaSuitCauseNumber))
			{
				return new Tuple<bool, string>(true, "MvbaSuitCauseNumber has a value");
			}

			if (!(existingAccount.SuitInformationSource is null) && 
			    !InformationSource.IsTaxOffice(existingAccount.SuitInformationSource) &&
			    existingAccount.MvbaJudgmentDate.HasValue)
			{
				return new Tuple<bool, string>(true, "MvbaJudgmentDate has a value");
			}

			if (!(existingAccount.BankruptcyInformationSource is null) && 
			    !InformationSource.IsTaxOffice(existingAccount.BankruptcyInformationSource) &&
			    !string.IsNullOrEmpty(existingAccount.MvbaBankruptcyCaseNumber))
			{
				return new Tuple<bool, string>(true, "MvbaBankruptcyCaseNumber has a value");
			}

			if (!(existingAccount.LegalInfoSource is null) && !InformationSource.IsTaxOffice(existingAccount.LegalInfoSource))
			{
				return new Tuple<bool, string>(true, "LegalInfoSource is not TaxOffice");
			}

			{
				if (existingAccount.History.Any(x => x.TypeCode == PropertyAccountHistoryType.Suit.Description))
				{
					return new Tuple<bool, string>(true, "Has Suit history item");
				}
				if (existingAccount.History.Any(x => x.TypeCode == PropertyAccountHistoryType.Bankruptcy.Description))
				{
					return new Tuple<bool, string>(true, "Has Bankruptcy history item");
				}
				var comments = existingAccount.History.Where(x => x.TypeCode == PropertyAccountHistoryType.Comment.Description).ToList();
				if (comments.Any())
				{
					var commentsSince2014 = comments.Where(x => x.CreateDate >= new DateTime(2014, 1, 1)).ToList();
					if (commentsSince2014.Any())
					{
						var commentsNotFromLegacySystem = commentsSince2014.Where(x => string.IsNullOrEmpty(x.Description) || !x.Description.Contains("(comment from the legacy system)")).ToList();
						if (commentsNotFromLegacySystem.Any())
						{
							return new Tuple<bool, string>(true, "Has non-legacy comment since 2014");
						}
					}
				}
			}
			if (existingAccount.Holds.Any())
			{
				var holdsOtherThanOther = existingAccount.Holds.Where(x => x.HoldKey != "Other").ToList();
				if (holdsOtherThanOther.Any())
				{
					if (holdsOtherThanOther.Any(x => x.AlteringUser != Common.Messaging.Constants.DataloadUserLoginName))
					{
						return new Tuple<bool, string>(true, "Has non-Other holds");
					}
				}
			}

			return new Tuple<bool, string>(false, null);
		}

		public static void UpdateHolds(PropertyAccount dlAccount, IHaveAccountHashes existingAccount, Func<string,IReadOnlyList<PropertyAccountHold>> getLocalAccountHolds)
		{
			if (existingAccount.HoldsHash == dlAccount.HoldHash)
			{
				return;
			}

			var localAccountHolds = getLocalAccountHolds(dlAccount.EnterprisePropertyAccountId);
			if (localAccountHolds is null || localAccountHolds.Count == 0)
			{
				return;
			}

			foreach (var localHold in localAccountHolds)
			{
				var dlHolds = dlAccount.Holds.Where(hold => hold.HoldKey == localHold.HoldKey).OrderByDescending(x=>x.Date).ToList();
				if (dlHolds.Count == 0)
				{
					if (localHold.AlteringUser != Common.Messaging.Constants.DataloadUserLoginName)
					{
						dlAccount.Holds.Add(localHold);
					}
					continue;
				}

				var dlHold = dlHolds.First();
				if (dlHolds.Count > 1)
				{
					foreach (var hold in dlHolds.Where(x => x != dlHold).ToList())
					{
						dlHolds.Remove(hold);
					}
				}

				if (dlHold.AlteringUser == Common.Messaging.Constants.DataloadUserLoginName)
				{
					dlHold.Date = localHold.Date;
				}
			}
		}

		protected override IEnumerable<PropertyAccount> Handle(Request request)
		{
			return FilterAccounts(request.IsPrimaryDataLoad, request.Existing, request.Debug, request.JurisdictionKey, request.Accounts, request.IsFromImpact, request.AccountsInSuitOrBankruptcy);
		}
	}
}