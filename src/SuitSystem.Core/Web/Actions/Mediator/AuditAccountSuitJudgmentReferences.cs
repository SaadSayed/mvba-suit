using System;
using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using Raven.Client.Documents;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class AuditAccountSuitJudgmentReferences : RequestHandler<AuditAccountSuitJudgmentReferences.Request, AuditAccountSuitJudgmentReferencesResult>
	{
		private readonly IMediator _mediator;
		private readonly IRepository _repository;
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public AuditAccountSuitJudgmentReferences(
			IMediator mediator,
			IRepository repository,
			IRavenDbRepository ravenDbRepository)
		{
			_mediator = mediator;
			_repository = repository;
			_ravenDbRepository = ravenDbRepository;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<AuditAccountSuitJudgmentReferencesResult>
		{

		}

		protected override AuditAccountSuitJudgmentReferencesResult Handle(Request request)
		{

			var result = new AuditAccountSuitJudgmentReferencesResult();
				
			var problemAccounts = ProcessAccounts(result);
			result.OutputFile = WriteProblemAccounts(problemAccounts);

			return result;
		}

		private string WriteProblemAccounts(IEnumerable<AccountSuitJudgmentAuditEntry> accounts)
		{
			var columnsInOrder = SuitJudgmentAccountAuditFileColumn.GetAll().OrderBy(x => x.OutputOrder).ToList();
			var columnHeaders = columnsInOrder.Select(x=>x.CsvColumnHeader).ToArray();
			var records = accounts
				.OrderBy(x => x.JurisdictionKey)
				.ThenBy(x => x.AccountNumber)
				.Select(x => new Record( columnsInOrder.Select(y=>y.GetValue(x)).ToArray(),
				columnHeaders))
				.ToList();

			var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records, "judgment_account_audit_" + _mediator.CurrentDateTime().ToString("yyyyMMdd.HHmmss") + ".csv")).Result;
			return outputFilePath;
		}

		private IEnumerable<AccountSuitJudgmentAuditEntry> ProcessAccounts(AuditAccountSuitJudgmentReferencesResult result)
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
					lookup = accounts.GroupBy(x => EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber))
						.ToDictionary(x => x.Key, x => x.First());
				}

				var suitAccountSeen = new HashSet<string>();
				var accountsSeen = new HashSet<string>();
				var tractPropertyAccounts = _repository.ExecuteRawSqlQuery(new SuitAccountReferencesRawSqlQuery(jurisdiction.Key));
				foreach (var items in tractPropertyAccounts.GroupBy(x=>x.GetField<string>(nameof(AccountSuitAuditEntry.AccountNumber))))
				{
					var item = items
						.Select(GetAuditEntry)
						.OrderByDescending(x => x.DateFiled)
						.ThenBy(x=>x.SuitType.Equals("intervention", StringComparison.CurrentCultureIgnoreCase) ? 1 : 0) // prefer non-interventions
						.First();
					result.TractPropertyAccountCount++;

					if (!suitAccountSeen.Add(item.AccountKey + item.ControlNumber))
					{
						continue; // dup?
					}
					
					accountsSeen.Add(item.AccountKey);

					if (!lookup.TryGetValue(item.AccountKey, out var linkedAccount))
					{
						if (!item.Inactive && item.JudgmentDate.HasValue)
						{
							item.Issues = "Suit account with a JudgmentDate is not in dataload.";
							yield return item;
						}

						continue;
					}

					if (JudgmentDatesMismatch(linkedAccount, item))
					{
						yield return item;
					}
				}

				foreach (var item in AddAccountsWithJudgmentDatesNotInImpact(lookup.Values, accountsSeen))
				{
					yield return item;
				}
			}
		}

		private static AccountSuitJudgmentAuditEntry GetAuditEntry(Record first)
		{
			var item = new AccountSuitJudgmentAuditEntry
			{
				CaseId = first.GetField<string>(nameof(AccountSuitJudgmentAuditEntry.CaseId)).ToInt32(),
				ControlNumber = first.GetField<string>(nameof(AccountSuitJudgmentAuditEntry.ControlNumber)),
				CauseNumber = first.GetField<string>(nameof(AccountSuitJudgmentAuditEntry.CauseNumber)),
				FilingCounty = first.GetField<string>(nameof(AccountSuitJudgmentAuditEntry.FilingCounty)),
				SuitType = first.GetField<string>(nameof(AccountSuitJudgmentAuditEntry.SuitType)).ToTitleCase(),
				InSale = first.GetField<string>("Sales") != "0",
				InSetting = first.GetField<string>("Settings") != "0",
				PlaintiffStyling = first.GetField<string>(nameof(AccountSuitJudgmentAuditEntry.PlaintiffStyling)),
				DefendantStyling = first.GetField<string>(nameof(AccountSuitJudgmentAuditEntry.DefendantStyling)),
				AccountNumber = first.GetField<string>(nameof(AccountSuitJudgmentAuditEntry.AccountNumber)),
				Inactive = first.GetField<string>("Inactives") != "0", // could be 0, 1, 2, or 3
				JurisdictionKey = first.GetField<string>("JurisdictionCode"),
			};
			if (DateTime.TryParse(first.GetField<string>(nameof(AccountSuitJudgmentAuditEntry.DateCreated)), out var dateCreated))
			{
				item.DateCreated = dateCreated;
			}

			if (DateTime.TryParse(first.GetField<string>(nameof(AccountSuitJudgmentAuditEntry.DateFiled)), out var fileDate))
			{
				item.DateFiled = fileDate;
			}

			if (DateTime.TryParse(first.GetField<string>(nameof(AccountSuitJudgmentAuditEntry.JudgmentDate)), out var judgmentDate))
			{
				item.JudgmentDate = judgmentDate;
			}

			return item;
		}

		private static bool JudgmentDatesMismatch(IHaveSuitAccountAuditFields linkedAccount, AccountSuitJudgmentAuditEntry item)
		{
			if (!linkedAccount.MvbaJudgmentDate.HasValue)
			{
				if (item.Inactive)
				{
					return false; // case or tract or tpa is inactive and not referenced in the account, no problem
				}

				if (!item.JudgmentDate.HasValue)
				{
					return false; // both are null, nothing to do here
				}

				item.Issues = "Dataload account does not have the MVBA judgment date.";
				return true;

			}

			if (linkedAccount.MvbaJudgmentDate.DisplayAs_9_23_1976() != item.JudgmentDate.DisplayAs_9_23_1976())
			{
				if (item.Inactive)
				{
					item.Issues = "Dataload account MVBA suit judgment date ("+linkedAccount.MvbaJudgmentDate.DisplayAs_9_23_1976()+") should be blank b/c the account is inactive in the suit.";
				}
				else
				{
					item.Issues = "Wrong MVBA suit judgment date (" + linkedAccount.MvbaJudgmentDate.DisplayAs_9_23_1976() + ").";
				}

				return true;
			}

			return false;
		}

		private static IEnumerable<AccountSuitJudgmentAuditEntry> AddAccountsWithJudgmentDatesNotInImpact(Dictionary<string, AccountAuditSearchIndexRow>.ValueCollection suitAccountAuditSearchIndexRows, ICollection<string> seen)
		{
			// add any accounts that have mvba judgment date that we haven't seen
			// after processing all tract property accounts in that jurisdiction
			var accountsToAdd = suitAccountAuditSearchIndexRows
				.Where(x => x.MvbaJudgmentDate.HasValue)
				.Where(x => !seen.Contains(EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber)))
				.Select(GetAccountSuitJudgmentAuditEntry);
			return accountsToAdd;
		}

        private static AccountSuitJudgmentAuditEntry GetAccountSuitJudgmentAuditEntry(AccountAuditSearchIndexRow account)
        {
            return new AccountSuitJudgmentAuditEntry
            {
                AccountNumber = account.AccountNumber,
                JurisdictionKey = account.JurisdictionKey,
                Issues = "No matching suit for dataload account having judgment date ("+account.MvbaJudgmentDate.DisplayAs_9_23_1976()+")."
            };
        }
    }

	public class AuditAccountSuitJudgmentReferencesResult
	{
		public int TractPropertyAccountCount { get;set; }
		public int DataloadAccountCount { get;set; }
		public string OutputFile { get;set; }
	}

	public class AccountSuitJudgmentAuditEntry
	{
		public string ControlNumber { get; set; }
		public string CauseNumber { get; set; }
		public int CaseId { get; set; } // so can link to details page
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
		public string Issues { get;set; }
		public DateTime? DateFiled { get; set; }
		public string JurisdictionKey { get; set; }
		public DateTime? JudgmentDate { get; set; }
	}

			public class SuitJudgmentAccountAuditFileColumn : NamedConstant<SuitJudgmentAccountAuditFileColumn>
	{
		public static readonly SuitJudgmentAccountAuditFileColumn JurisdictionKey = new SuitJudgmentAccountAuditFileColumn("jurisdiction-key","Jurisdiction", 0, x=>x.JurisdictionKey);
		public static readonly SuitJudgmentAccountAuditFileColumn AccountNumber = new SuitJudgmentAccountAuditFileColumn("account-number","AccountNumber", 10, x=>x.AccountNumber);
		public static readonly SuitJudgmentAccountAuditFileColumn Issues = new SuitJudgmentAccountAuditFileColumn("issues","Issues", 15, x=>x.Issues);
		public static readonly SuitJudgmentAccountAuditFileColumn ControlNumber = new SuitJudgmentAccountAuditFileColumn("control-number","ControlNumber", 20, x=>x.ControlNumber);
		public static readonly SuitJudgmentAccountAuditFileColumn CauseNumber = new SuitJudgmentAccountAuditFileColumn("cause-number","CauseNumber", 30, x=>x.CauseNumber);
		public static readonly SuitJudgmentAccountAuditFileColumn SuitType = new SuitJudgmentAccountAuditFileColumn("suit-type","SuitType", 40, x=>x.SuitType);
		public static readonly SuitJudgmentAccountAuditFileColumn PlaintiffStyling = new SuitJudgmentAccountAuditFileColumn("plaintiff-styling","PlaintiffStyling", 50, x=>x.PlaintiffStyling);
		public static readonly SuitJudgmentAccountAuditFileColumn DefendantStyling = new SuitJudgmentAccountAuditFileColumn("defendant-styling","DefendantStyling", 60, x=>x.DefendantStyling);
		public static readonly SuitJudgmentAccountAuditFileColumn CreateDate = new SuitJudgmentAccountAuditFileColumn("create-date","CreateDate", 70, x=>x.DateCreated.DisplayAs_9_23_1976());
		public static readonly SuitJudgmentAccountAuditFileColumn FilingCounty = new SuitJudgmentAccountAuditFileColumn("filing-county","FilingCounty", 80, x=>x.FilingCounty);
		public static readonly SuitJudgmentAccountAuditFileColumn DateFiled = new SuitJudgmentAccountAuditFileColumn("date-filed","DateFiled", 90, x=>x.DateFiled.DisplayAs_9_23_1976());
		public static readonly SuitJudgmentAccountAuditFileColumn InSale = new SuitJudgmentAccountAuditFileColumn("in-sale","InSale", 100, x=>x.InSale.ToString());
		public static readonly SuitJudgmentAccountAuditFileColumn InSetting = new SuitJudgmentAccountAuditFileColumn("in-setting","InSetting", 110, x=>x.InSetting.ToString());
		public static readonly SuitJudgmentAccountAuditFileColumn JudgmentDate = new SuitJudgmentAccountAuditFileColumn("judgment-date","JudgmentDate", 120, x=>x.JudgmentDate.DisplayAs_9_23_1976());

		private SuitJudgmentAccountAuditFileColumn(string key, string csvColumnHeader, int outputOrder, Func<AccountSuitJudgmentAuditEntry, string> getValue)
		{
			CsvColumnHeader = csvColumnHeader;
			OutputOrder = outputOrder;
			GetValue = getValue;
			Add(key, this);
		}
		public string CsvColumnHeader { get; }
		public int OutputOrder { get; }
		public Func<AccountSuitJudgmentAuditEntry, string> GetValue { get; }
	}

}