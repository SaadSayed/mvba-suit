using System;
using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using Raven.Client.Documents;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class AuditAccountSuitReferences : RequestHandler<AuditAccountSuitReferences.Request, AuditAccountSuitReferencesResult>
	{
		private readonly IMediator _mediator;
		private readonly IRepository _repository;
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public AuditAccountSuitReferences(
			IMediator mediator,
			IRepository repository,
			IRavenDbRepository ravenDbRepository)
		{
			_mediator = mediator;
			_repository = repository;
			_ravenDbRepository = ravenDbRepository;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<AuditAccountSuitReferencesResult>
		{

		}

		protected override AuditAccountSuitReferencesResult Handle(Request request)
		{

			var result = new AuditAccountSuitReferencesResult();
				
			var problemAccounts = ProcessAccounts(result);
			result.OutputFile = WriteProblemAccounts(problemAccounts);

			return result;
		}

		private string WriteProblemAccounts(IEnumerable<AccountSuitAuditEntry> accounts)
		{
			var columnsInOrder = SuitAccountAuditFileColumn.GetAll().OrderBy(x => x.OutputOrder).ToList();
			var columnHeaders = columnsInOrder.Select(x=>x.CsvColumnHeader).ToArray();
			var records = accounts
				.OrderBy(x => x.JurisdictionKey)
				.ThenBy(x => x.AccountNumber)
				.Select(x => new Record( columnsInOrder.Select(y=>y.GetValue(x)).ToArray(),
				columnHeaders))
				.ToList();

			var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records, "account_audit_" + _mediator.CurrentDateTime().ToString("yyyyMMdd.HHmmss") + ".csv")).Result;
			return outputFilePath;
		}

		private IEnumerable<AccountSuitAuditEntry> ProcessAccounts(AuditAccountSuitReferencesResult result)
		{
            foreach (var jurisdiction in _mediator.GetAllJurisdictions())
			{
				Dictionary<string, AccountAuditSearchIndexRow> lookup;
				Dictionary<string, AccountAuditSearchIndexRow> strippedLookup;

				// fetch the data from ravendb and put in lookup
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var key = jurisdiction.Key; // fix access to modified closure
					var query = session.Query<AccountAuditSearchIndexRow, AccountAuditSearchIndex>()
						.Where(x => x.JurisdictionKey == key)
						.ProjectInto<AccountAuditSearchIndexRow>();
					var accounts = session.GetAllFrom(query).ToList();
					result.DataloadAccountCount += accounts.Count;
					lookup = accounts.GroupBy(x => EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber))
						.ToDictionary(x => x.Key, x => x.First());
					strippedLookup = accounts.GroupBy(x => EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, StripAccountNumber(x.AccountNumber)))
						.ToDictionary(x => x.Key, x => x.First());
				}

				var suitAccountSeen = new HashSet<string>();
				var accountsSeen = new HashSet<string>();
				var tractPropertyAccounts = _repository.ExecuteRawSqlQuery(new SuitAccountReferencesRawSqlQuery(jurisdiction.Key));
				foreach (var items in tractPropertyAccounts
					         .Select(GetAuditEntry)
					         .Where(x=>!(x.TpaEnterprisePropertyAccountId is null))
					         .GroupBy(x=>x.TpaEnterprisePropertyAccountId))
				{
					var suits = items
						.OrderBy(x => x.Inactive ? 1 : 0)
						.ThenBy(x => x.SuitType.Equals("intervention", StringComparison.CurrentCultureIgnoreCase) ? 1 : 0) // prefer non-interventions
						.ThenByDescending(x => x.DateFiled)
						.ToList();
					var item = suits.First();
					item.SuitControlNumbers = suits.Select(x => x.ControlNumber).ToList();
					result.TractPropertyAccountCount++;

					if (!suitAccountSeen.Add(item.TpaEnterprisePropertyAccountId + item.ControlNumber))
					{
						continue; // dup?
					}

					lookup.TryGetValue(item.TpaEnterprisePropertyAccountId, out var linkedAccount);
					accountsSeen.Add(item.TpaEnterprisePropertyAccountId);
					if (linkedAccount is null)
					{
						if (item.AccountKey != item.TpaEnterprisePropertyAccountId)
						{
							// try the other key
							if (lookup.ContainsKey(item.AccountKey))
							{
								item.Issues.Add("(" + item.TpaEnterprisePropertyAccountId + ") doesn't match a dataload account but (" + item.AccountKey + ") does.");
							}
						}

						// try removing leading zeroes and non-alphanumerics
						var strippedAccountNumber = StripAccountNumber(item.AccountNumber);
						var strippedKey = PropertyAccount.TryCreateEnterprisePropertyAccountId(item.JurisdictionKey, strippedAccountNumber) ?? "";
						if (strippedAccountNumber != item.AccountNumber && strippedLookup.ContainsKey(strippedKey))
						{
							item.Issues.Add("("+item.TpaEnterprisePropertyAccountId+") does not match a dataload account but ("+strippedKey+") does.");
						}

						if (!item.Inactive)
						{
							item.Issues.Add("Suit account not in dataload.");
						}
					}
					else
					{
						item.AccountNumber = linkedAccount.AccountNumber;
						if (item.TpaEnterprisePropertyAccountId != item.AccountKey)
						{
							item.Issues.Add("dataload account number != tpa EnterprisePropertyAccountId account number in the suit.");
						}
                        AuditAccountSuitMissingTpaEpaIdReferences.CheckForCauseNumberMismatch(linkedAccount, item);
					}

					if (item.Issues.Any())
					{
						yield return item;
					}
				}

				foreach (var item in AddAccountsWithSuitReferencesNotInImpact(lookup.Values, accountsSeen))
				{
					yield return item;
				}
			}

            yield break;

            string StripAccountNumber(string an)
            {
                var start = "";
                if (char.IsLetter(an[0]))
                {
                    start = an.Substring(0,1);
                    an = an.Substring(1);
                }

                an = new string(an.Where(char.IsLetterOrDigit).ToArray());
                an = an.TrimStart('0');
                return start + an;
            }
        }

		private static AccountSuitAuditEntry GetAuditEntry(Record first)
		{
			var item = new AccountSuitAuditEntry
			{
				CaseId = first.GetField<string>(nameof(AccountSuitAuditEntry.CaseId)).ToInt32(),
				ControlNumber = first.GetField<string>(nameof(AccountSuitAuditEntry.ControlNumber)),
				CauseNumber = first.GetField<string>(nameof(AccountSuitAuditEntry.CauseNumber)),
				FilingCounty = first.GetField<string>(nameof(AccountSuitAuditEntry.FilingCounty)),
				SuitType = first.GetField<string>(nameof(AccountSuitAuditEntry.SuitType)).ToTitleCase(),
				TpaEnterprisePropertyAccountId = first.GetField<string>(nameof(AccountSuitAuditEntry.TpaEnterprisePropertyAccountId)).EmptyToNull(),
				InSale = first.GetField<string>("Sales") != "0",
				InSetting = first.GetField<string>("Settings") != "0",
				PlaintiffStyling = first.GetField<string>(nameof(AccountSuitAuditEntry.PlaintiffStyling)),
				DefendantStyling = first.GetField<string>(nameof(AccountSuitAuditEntry.DefendantStyling)),
				AccountNumber = first.GetField<string>(nameof(AccountSuitAuditEntry.AccountNumber)),
				Inactive = first.GetField<string>("Inactives") != "0", // could be 0, 1, 2, or 3
				JurisdictionKey = first.GetField<string>("JurisdictionCode")
			};
			if (DateTime.TryParse(first.GetField<string>(nameof(AccountSuitAuditEntry.DateCreated)), out var dateCreated))
			{
				item.DateCreated = dateCreated;
			}

			if (DateTime.TryParse(first.GetField<string>(nameof(AccountSuitAuditEntry.DateFiled)), out var fileDate))
			{
				item.DateFiled = fileDate;
			}

			return item;
		}

		private static IEnumerable<AccountSuitAuditEntry> AddAccountsWithSuitReferencesNotInImpact(Dictionary<string, AccountAuditSearchIndexRow>.ValueCollection suitAccountAuditSearchIndexRows, ICollection<string> accountsSeen)
		{
			// add any accounts that have mvba suit cause number that we haven't seen
			// after processing all tract property accounts in that jurisdiction
			var accountsToAdd = suitAccountAuditSearchIndexRows
				.Where(x => !string.IsNullOrEmpty(x.MvbaSuitCauseNumber))
				.Where(x => !accountsSeen.Contains(EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber)))
				.Select(GetAccountSuitAuditEntry);
			return accountsToAdd;
		}

        private static AccountSuitAuditEntry GetAccountSuitAuditEntry(AccountAuditSearchIndexRow account)
        {
            return new AccountSuitAuditEntry
            {
                AccountNumber = account.AccountNumber,
                JurisdictionKey = account.JurisdictionKey,
                MvbaCauseNumber = account.MvbaSuitCauseNumber,
                ClientCauseNumber = account.ClientSuitCauseNumber,
                Issues = new List<string>{"No matching suit for dataload account."}
            };
        }
    }

	public class AuditAccountSuitReferencesResult
	{
		public int TractPropertyAccountCount { get;set; }
		public int DataloadAccountCount { get;set; }
		public string OutputFile { get;set; }
	}

	public class AccountSuitAuditEntry : IHaveFieldsForCheck
    {
        public string ControlNumber { get; set; }
		public string CauseNumber { get; set; }
		public int CaseId { get; set; }
		public DateTime? DateCreated { get; set; }
		public string SuitType { get; set; }
		public string FilingCounty { get; set; }
		public bool Inactive { get; set; }
		public bool InSale { get; set; }
		public bool InSetting { get; set; }
		public string PlaintiffStyling { get; set; }
		public string DefendantStyling { get; set; }
		public string AccountKey => EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(JurisdictionKey, AccountNumber);
		public string AccountNumber { get; set; }
		public List<string> Issues { get;set; } = new List<string>();
        public DateTime? DateFiled { get; set; }
		public string JurisdictionKey { get; set; }
		public string ClientCauseNumber { get; set; }
		public List<string> SuitControlNumbers { get; set; } = new List<string>();
        public string MvbaCauseNumber { get; set; }
		public string TpaEnterprisePropertyAccountId;
	}

		public class SuitAccountAuditFileColumn : NamedConstant<SuitAccountAuditFileColumn>
	{
		public static readonly SuitAccountAuditFileColumn JurisdictionKey = new SuitAccountAuditFileColumn("jurisdiction-key","Jurisdiction", 0, x=>x.JurisdictionKey);
		public static readonly SuitAccountAuditFileColumn AccountNumber = new SuitAccountAuditFileColumn("account-number","AccountNumber", 10, x=>x.AccountNumber);
		public static readonly SuitAccountAuditFileColumn EnterprisePropertyAccountId = new SuitAccountAuditFileColumn("epa","EnterprisePropertyAccountId", 12, x=>PropertyAccount.TryCreateEnterprisePropertyAccountId(x.JurisdictionKey,x.AccountNumber));
		public static readonly SuitAccountAuditFileColumn MvbaCauseNumber = new SuitAccountAuditFileColumn("mvba-cause-number","AccountMvbaCauseNumber", 14, x=>x.MvbaCauseNumber);
		public static readonly SuitAccountAuditFileColumn ClientCauseNumber = new SuitAccountAuditFileColumn("client-cause-number","AccountClientCauseNumber", 15, x=>x.ClientCauseNumber);
		public static readonly SuitAccountAuditFileColumn Issues = new SuitAccountAuditFileColumn("issues","Issues", 15, x=>x.Issues.Join(";").Replace(".;",";"));
		public static readonly SuitAccountAuditFileColumn ControlNumber = new SuitAccountAuditFileColumn("control-number","ControlNumber", 20, x=>x.ControlNumber);
		public static readonly SuitAccountAuditFileColumn CauseNumber = new SuitAccountAuditFileColumn("cause-number","CauseNumber", 30, x=>x.CauseNumber);
		public static readonly SuitAccountAuditFileColumn SuitType = new SuitAccountAuditFileColumn("suit-type","SuitType", 40, x=>x.SuitType);
		public static readonly SuitAccountAuditFileColumn TpaEnterprisePropertyAccountId = new SuitAccountAuditFileColumn("tpa-epa","TPAEnterprisePropertyAccountId", 45, x=>x.TpaEnterprisePropertyAccountId);
		public static readonly SuitAccountAuditFileColumn CreateDate = new SuitAccountAuditFileColumn("create-date","CreateDate", 70, x=>x.DateCreated.DisplayAs_9_23_1976());
		public static readonly SuitAccountAuditFileColumn FilingCounty = new SuitAccountAuditFileColumn("filing-county","FilingCounty", 80, x=>x.FilingCounty);
		public static readonly SuitAccountAuditFileColumn DateFiled = new SuitAccountAuditFileColumn("date-filed","DateFiled", 90, x=>x.DateFiled.DisplayAs_9_23_1976());
		public static readonly SuitAccountAuditFileColumn InSale = new SuitAccountAuditFileColumn("in-sale","InSale", 100, x=>x.InSale.ToString());
		public static readonly SuitAccountAuditFileColumn InSetting = new SuitAccountAuditFileColumn("in-setting","InSetting", 110, x=>x.InSetting.ToString());
		public static readonly SuitAccountAuditFileColumn SuitControlNumbersInOrder = new SuitAccountAuditFileColumn("suit-control-numbers-in-order","SuitControlNumbersInOrder", 120, x=>x.SuitControlNumbers.Join(";"));

		private SuitAccountAuditFileColumn(string key, string csvColumnHeader, int outputOrder, Func<AccountSuitAuditEntry, string> getValue)
		{
			CsvColumnHeader = csvColumnHeader;
			OutputOrder = outputOrder;
			GetValue = getValue;
			Add(key, this);
		}
		public string CsvColumnHeader { get; }
		public int OutputOrder { get; }
		public Func<AccountSuitAuditEntry, string> GetValue { get; }
	}

}