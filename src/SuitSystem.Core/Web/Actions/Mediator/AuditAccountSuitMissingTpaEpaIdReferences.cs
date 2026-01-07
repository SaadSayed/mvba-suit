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
	public sealed class AuditAccountSuitMissingTpaEpaIdReferences : RequestHandler<AuditAccountSuitMissingTpaEpaIdReferences.Request, AuditAccountSuitMissingTpaEpaIdReferencesResult>
	{
		private readonly IMediator _mediator;
		private readonly IRepository _repository;
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public AuditAccountSuitMissingTpaEpaIdReferences(
			IMediator mediator,
			IRepository repository,
			IRavenDbRepository ravenDbRepository)
		{
			_mediator = mediator;
			_repository = repository;
			_ravenDbRepository = ravenDbRepository;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<AuditAccountSuitMissingTpaEpaIdReferencesResult>
		{

		}

		protected override AuditAccountSuitMissingTpaEpaIdReferencesResult Handle(Request request)
		{

			var result = new AuditAccountSuitMissingTpaEpaIdReferencesResult();
				
			var problemAccounts = ProcessAccounts(result);
			result.OutputFile = WriteProblemAccounts(problemAccounts);

			return result;
		}

		private string WriteProblemAccounts(IEnumerable<AccountSuitMissingTpaEpaIdAuditEntry> accounts)
		{
			var columnsInOrder = SuitAccountMissingTpaEpaIdAuditFileColumn.GetAll().OrderBy(x => x.OutputOrder).ToList();
			var columnHeaders = columnsInOrder.Select(x=>x.CsvColumnHeader).ToArray();
			var records = accounts
				.OrderBy(x => x.JurisdictionKey)
				.ThenBy(x => x.AccountNumber)
				.Select(x => new Record( columnsInOrder.Select(y=>y.GetValue(x)).ToArray(),
				columnHeaders))
				.ToList();

			var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records, "account_audit_MissingTpaEpaId_" + _mediator.CurrentDateTime().ToString("yyyyMMdd.HHmmss") + ".csv")).Result;
			return outputFilePath;
		}

		private IEnumerable<AccountSuitMissingTpaEpaIdAuditEntry> ProcessAccounts(AuditAccountSuitMissingTpaEpaIdReferencesResult result)
		{
            foreach (var jurisdiction in _mediator.GetAllJurisdictions())
			{
				Dictionary<string, AccountAuditSearchIndexRow> lookup;

				// fetch the data from ravendb and put in lookup
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var key = jurisdiction.Key; // fix access to modified closure
					var query = session.Query<AccountAuditSearchIndexRow, AccountAuditSearchIndex>()
						.Where(x => x.JurisdictionKey == key)
						.ProjectInto<AccountAuditSearchIndexRow>();
					var accounts = session.GetAllFrom(query).ToList();
					result.DataloadAccountCount += accounts.Count;
					lookup = accounts
						.GroupBy(x => EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, StripAccountNumber(x.AccountNumber)))
						.ToDictionary(x => x.Key, x => x.First());
				}

				var suitAccountSeen = new HashSet<string>();
				var tractPropertyAccounts = _repository.ExecuteRawSqlQuery(new SuitAccountReferencesRawSqlQuery(jurisdiction.Key));
				var accountSuitMissingTpaEpaIdAuditEntries = tractPropertyAccounts
					.Select(GetAuditEntry)
					.Where(x=>x.TpaEnterprisePropertyAccountId is null)
					.GroupBy(x=>PropertyAccount.TryCreateEnterprisePropertyAccountId(x.JurisdictionKey, StripAccountNumber(x.AccountNumber)));
				foreach (var items in accountSuitMissingTpaEpaIdAuditEntries)
				{
					var suits = items
						.OrderBy(x => x.Inactive ? 1 : 0)
						.ThenBy(x => x.SuitType.Equals("intervention", StringComparison.CurrentCultureIgnoreCase) ? 1 : 0) // prefer non-interventions
						.ThenByDescending(x => x.DateFiled)
						.ToList();
					var item = suits.First();
					item.SuitControlNumbers = suits.Select(x => x.ControlNumber).ToList();
					result.TractPropertyAccountCount++;
					var syntheticTpaEpaId = items.Key;

					if (!suitAccountSeen.Add(syntheticTpaEpaId + item.ControlNumber))
					{
						continue; // dup?
					}

					lookup.TryGetValue(item.AccountKey, out var linkedAccount);
					if (linkedAccount is null)
					{
						// try the other key
						lookup.TryGetValue(syntheticTpaEpaId, out linkedAccount);
					}
					
					if (linkedAccount is null)
					{
						continue;
					}

					CheckForCauseNumberMismatch(linkedAccount, item);

					yield return item; // all accounts that can be matched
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

		private static AccountSuitMissingTpaEpaIdAuditEntry GetAuditEntry(Record first)
		{
			var item = new AccountSuitMissingTpaEpaIdAuditEntry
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

        internal static void CheckForCauseNumberMismatch(IHaveSuitAccountAuditFields linkedAccount, IHaveFieldsForCheck item)
		{
			item.MvbaCauseNumber = linkedAccount.MvbaSuitCauseNumber;
			item.ClientCauseNumber = linkedAccount.ClientSuitCauseNumber;
			if (string.IsNullOrEmpty(linkedAccount.MvbaSuitCauseNumber))
			{
				if (item.Inactive)
				{
					return; // case or tract or tpa is inactive and not referenced in the account, no problem
				}

				item.Issues.Add("Dataload account does not have the suit cause number.");
				return;

			}

			if (!linkedAccount.MvbaSuitCauseNumber.Equals(item.CauseNumber, StringComparison.CurrentCultureIgnoreCase))
			{
				// ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
				if (item.Inactive)
				{
					item.Issues.Add("Dataload account MVBA suit cause number should be blank b/c the account is inactive in the suit.");
				}
				else
				{
					item.Issues.Add("Wrong MVBA suit cause number.");
				}
			}
		}
    }

	public class AuditAccountSuitMissingTpaEpaIdReferencesResult
	{
		public int TractPropertyAccountCount { get;set; }
		public int DataloadAccountCount { get;set; }
		public string OutputFile { get;set; }
	}

    public interface IHaveFieldsForCheck
    {
        string MvbaCauseNumber { set; }
        string ClientCauseNumber { set; }
        List<string> Issues { get; }
        string CauseNumber { get; }
        bool Inactive { get; }
    }

	public class AccountSuitMissingTpaEpaIdAuditEntry : IHaveFieldsForCheck
    {
        public List<string> SuitControlNumbers { get; set; } = new List<string>();

        public string ControlNumber { get; set; }
		public string CauseNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int CaseId { get; set; }
		public DateTime? DateCreated { get; set; }
		public string SuitType { get; set; }
		public string FilingCounty { get; set; }
		public bool Inactive { get; set; }
		public bool InSale { get; set; }
		public bool InSetting { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string PlaintiffStyling { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string DefendantStyling { get; set; }
		public string AccountKey => EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(JurisdictionKey, AccountNumber);
		public string AccountNumber { get; set; }
		public List<string> Issues { get;set; } = new List<string>();
        public DateTime? DateFiled { get; set; }
		public string JurisdictionKey { get; set; }
		public string ClientCauseNumber { get; set; }
		public string MvbaCauseNumber { get; set; }
		public string TpaEnterprisePropertyAccountId;
	}

	public class SuitAccountMissingTpaEpaIdAuditFileColumn : NamedConstant<SuitAccountMissingTpaEpaIdAuditFileColumn>
	{
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn JurisdictionKey = new SuitAccountMissingTpaEpaIdAuditFileColumn("jurisdiction-key","Jurisdiction", 0, x=>x.JurisdictionKey);
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn AccountNumber = new SuitAccountMissingTpaEpaIdAuditFileColumn("account-number","AccountNumber", 10, x=>x.AccountNumber);
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn EnterprisePropertyAccountId = new SuitAccountMissingTpaEpaIdAuditFileColumn("epa","EnterprisePropertyAccountId", 12, x=>PropertyAccount.TryCreateEnterprisePropertyAccountId(x.JurisdictionKey,x.AccountNumber));
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn MvbaCauseNumber = new SuitAccountMissingTpaEpaIdAuditFileColumn("mvba-cause-number","AccountMvbaCauseNumber", 14, x=>x.MvbaCauseNumber);
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn ClientCauseNumber = new SuitAccountMissingTpaEpaIdAuditFileColumn("client-cause-number","AccountClientCauseNumber", 15, x=>x.ClientCauseNumber);
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn Issues = new SuitAccountMissingTpaEpaIdAuditFileColumn("issues","Issues", 15, x=>x.Issues.Join(";").Replace(".;",";"));
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn ControlNumber = new SuitAccountMissingTpaEpaIdAuditFileColumn("control-number","ControlNumber", 20, x=>x.ControlNumber);
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn CauseNumber = new SuitAccountMissingTpaEpaIdAuditFileColumn("cause-number","CauseNumber", 30, x=>x.CauseNumber);
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn SuitType = new SuitAccountMissingTpaEpaIdAuditFileColumn("suit-type","SuitType", 40, x=>x.SuitType);
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn CreateDate = new SuitAccountMissingTpaEpaIdAuditFileColumn("create-date","CreateDate", 70, x=>x.DateCreated.DisplayAs_9_23_1976());
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn FilingCounty = new SuitAccountMissingTpaEpaIdAuditFileColumn("filing-county","FilingCounty", 80, x=>x.FilingCounty);
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn DateFiled = new SuitAccountMissingTpaEpaIdAuditFileColumn("date-filed","DateFiled", 90, x=>x.DateFiled.DisplayAs_9_23_1976());
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn InSale = new SuitAccountMissingTpaEpaIdAuditFileColumn("in-sale","InSale", 100, x=>x.InSale.ToString());
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn InSetting = new SuitAccountMissingTpaEpaIdAuditFileColumn("in-setting","InSetting", 110, x=>x.InSetting.ToString());
		public static readonly SuitAccountMissingTpaEpaIdAuditFileColumn SuitControlNumbersInOrder = new SuitAccountMissingTpaEpaIdAuditFileColumn("suit-control-numbers-in-order","SuitControlNumbersInOrder", 120, x=>x.SuitControlNumbers.Join(";"));

		private SuitAccountMissingTpaEpaIdAuditFileColumn(string key, string csvColumnHeader, int outputOrder, Func<AccountSuitMissingTpaEpaIdAuditEntry, string> getValue)
		{
			CsvColumnHeader = csvColumnHeader;
			OutputOrder = outputOrder;
			GetValue = getValue;
			Add(key, this);
		}
		public string CsvColumnHeader { get; }
		public int OutputOrder { get; }
		public Func<AccountSuitMissingTpaEpaIdAuditEntry, string> GetValue { get; }
	}

}