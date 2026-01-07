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
	public sealed class AuditAccountBankruptcyReferences : RequestHandler<AuditAccountBankruptcyReferences.Request, AuditAccountBankruptcyReferencesResult>
	{
		private readonly IMediator _mediator;
		private readonly IRepository _repository;
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public AuditAccountBankruptcyReferences(
			IMediator mediator,
			IRepository repository,
			IRavenDbRepository ravenDbRepository)
		{
			_mediator = mediator;
			_repository = repository;
			_ravenDbRepository = ravenDbRepository;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<AuditAccountBankruptcyReferencesResult>
		{

		}

		protected override AuditAccountBankruptcyReferencesResult Handle(Request request)
		{

			var result = new AuditAccountBankruptcyReferencesResult();
				
			var problemAccounts = ProcessAccounts(result);
			result.OutputFile = WriteProblemAccounts(problemAccounts);

			return result;
		}

		private string WriteProblemAccounts(IEnumerable<AccountBankruptcyAuditEntry> accounts)
		{
			var columnsInOrder = BankruptcyAccountAuditFileColumn.GetAll().OrderBy(x => x.OutputOrder).ToList();
			var columnHeaders = columnsInOrder.Select(x=>x.CsvColumnHeader).ToArray();
			var records = accounts
				.OrderBy(x => x.JurisdictionKey)
				.ThenBy(x => x.AccountNumber)
				.Select(x => new Record( columnsInOrder.Select(y=>y.GetValue(x)).ToArray(),
				columnHeaders))
				.ToList();

			var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records, "bankruptcy_account_audit_" + _mediator.CurrentDateTime().ToString("yyyyMMdd.HHmmss") + ".csv")).Result;
			return outputFilePath;
		}

		private IEnumerable<AccountBankruptcyAuditEntry> ProcessAccounts(AuditAccountBankruptcyReferencesResult result)
		{
			var currentDate = _mediator.CurrentDateTime();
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

				var bankruptcyAccountSeen = new HashSet<string>();
				var accountsSeen = new HashSet<string>();
				var bankruptcyPropertyAccounts = _repository.ExecuteRawSqlQuery(new BankruptcyAccountReferencesRawSqlQuery(jurisdiction.Key));
				foreach (var items in bankruptcyPropertyAccounts.GroupBy(x=>x.GetField<string>(nameof(AccountBankruptcyAuditEntry.AccountNumber))))
				{
					var item = items
						.Select(GetAuditEntry)
						.OrderByDescending(x => x.DateFiled)
						.First();
					result.TractPropertyAccountCount++;

					if (!bankruptcyAccountSeen.Add(item.AccountKey +"|"+ item.CaseNumber))
					{
						continue; // dup?
					}
					accountsSeen.Add(item.AccountKey);

					if (!lookup.TryGetValue(item.AccountKey, out var linkedAccount))
					{
						if (!item.Inactive)
						{
							var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(item.PropertyAccountId);
							var hasDelinquentTaxes = bankruptcyPropertyAccount.BankruptcyTaxRecords.Any(x => x.DelinquencyDate <= currentDate);
							if (hasDelinquentTaxes)
							{
								item.Issues = "Bankruptcy account not in dataload and has delinquent taxes.";
								yield return item;
							}
						}

						continue;
					}

					if (CaseNumberMismatch(linkedAccount, item))
					{
						yield return item;
					}

					// todo check judgment dates
				}

				foreach (var item in AddAccountsWithBankruptcyReferencesNotInImpact(lookup.Values, accountsSeen))
				{
					yield return item;
				}
			}
		}

		private static AccountBankruptcyAuditEntry GetAuditEntry(Record first)
		{
			var item = new AccountBankruptcyAuditEntry
			{
				CaseId = first.GetField<string>(nameof(AccountBankruptcyAuditEntry.CaseId)).ToInt32(),
				CaseNumber = first.GetField<string>(nameof(AccountBankruptcyAuditEntry.CaseNumber)),
				AccountNumber = first.GetField<string>(nameof(AccountBankruptcyAuditEntry.AccountNumber)),
				Inactive = first.GetField<string>("Inactives") != "0", // could be 0, 1, 2, or 3
				JurisdictionKey = first.GetField<string>("JurisdictionCode"),
				PropertyAccountId = first.GetField<string>(nameof(AccountBankruptcyAuditEntry.PropertyAccountId)).ToInt32()
			};
			if (DateTime.TryParse(first.GetField<string>(nameof(AccountBankruptcyAuditEntry.CreateDate)), out var dateCreated))
			{
				item.CreateDate = dateCreated;
			}

			if (DateTime.TryParse(first.GetField<string>(nameof(AccountBankruptcyAuditEntry.DateFiled)), out var fileDate))
			{
				item.DateFiled = fileDate;
			}

			return item;
		}

		private static bool CaseNumberMismatch(AccountAuditSearchIndexRow linkedAccount, AccountBankruptcyAuditEntry item)
		{
			if (string.IsNullOrEmpty(linkedAccount.MvbaBankruptcyCaseNumber))
			{
				if (item.Inactive)
				{
					return false; // case or tract or tpa is inactive and not referenced in the account, no problem
				}

				item.Issues = "Dataload account does not have the MVBA Bankruptcy case number.";
				return true;

			}

			if (!linkedAccount.MvbaBankruptcyCaseNumber.Equals(item.CaseNumber, StringComparison.CurrentCultureIgnoreCase))
			{
				if (item.Inactive)
				{
					item.Issues = "Dataload account MVBA Bankruptcy case number should be blank b/c the account is inactive in the Bankruptcy.";
					item.MvbaBankruptcyCaseNumber = linkedAccount.MvbaBankruptcyCaseNumber;
				}
				else
				{
					item.Issues = "Wrong MVBA Bankruptcy case number.";
					item.MvbaBankruptcyCaseNumber = linkedAccount.MvbaBankruptcyCaseNumber;
				}

				return true;
			}

			return false;
		}

		private static IEnumerable<AccountBankruptcyAuditEntry> AddAccountsWithBankruptcyReferencesNotInImpact(Dictionary<string, AccountAuditSearchIndexRow>.ValueCollection BankruptcyAccountAuditSearchIndexRows, ICollection<string> seen)
		{
			// add any accounts that have mvba Bankruptcy case number that we haven't seen
			// after processing all tract property accounts in that jurisdiction
			var accountsToAdd = BankruptcyAccountAuditSearchIndexRows
				.Where(x => !string.IsNullOrEmpty(x.MvbaBankruptcyCaseNumber))
				.Where(x => !seen.Contains(EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber)))
				.Select(GetAccountBankruptcyAuditEntry);
			return accountsToAdd;
		}

        private static AccountBankruptcyAuditEntry GetAccountBankruptcyAuditEntry(AccountAuditSearchIndexRow account)
        {
            return new AccountBankruptcyAuditEntry
            {
                AccountNumber = account.AccountNumber,
                JurisdictionKey = account.JurisdictionKey,
                Issues = "No matching Bankruptcy for dataload account MVBA Bankruptcy case number.",
                MvbaBankruptcyCaseNumber = account.MvbaBankruptcyCaseNumber
            };
        }
    }

	public class AuditAccountBankruptcyReferencesResult
	{
		public int TractPropertyAccountCount { get;set; }
		public int DataloadAccountCount { get;set; }
		public string OutputFile { get;set; }
	}

	public class AccountBankruptcyAuditEntry
	{
		public string TpaEnterprisePropertyAccountId { get; set; }
        public string CaseNumber { get; set; }
		public int CaseId { get; set; } // so can link to details page
		public DateTime? CreateDate { get; set; }
		public string AccountKey => EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(JurisdictionKey, AccountNumber);
		public string AccountNumber { get; set; }
		public string Issues { get;set; }
		public DateTime? DateFiled { get; set; }
		public string JurisdictionKey { get; set; }
		public bool Inactive { get; set; }
		public int PropertyAccountId { get; set; }
		public string MvbaBankruptcyCaseNumber { get; set; }
	}

	public class BankruptcyAccountAuditFileColumn : NamedConstant<BankruptcyAccountAuditFileColumn>
	{
		public static readonly BankruptcyAccountAuditFileColumn JurisdictionKey = new BankruptcyAccountAuditFileColumn("jurisdiction-key","Jurisdiction", 0, x=>x.JurisdictionKey);
		public static readonly BankruptcyAccountAuditFileColumn AccountNumber = new BankruptcyAccountAuditFileColumn("account-number","AccountNumber", 10, x=>x.AccountNumber);
		public static readonly BankruptcyAccountAuditFileColumn Issues = new BankruptcyAccountAuditFileColumn("issues","Issues", 15, x=>x.Issues);
		public static readonly BankruptcyAccountAuditFileColumn BankruptcyCaseNumber = new BankruptcyAccountAuditFileColumn("mvba-bankruptcy-case-number","MvbaBankruptcyCaseNumber", 20, x=>x.MvbaBankruptcyCaseNumber);
		public static readonly BankruptcyAccountAuditFileColumn CaseNumber = new BankruptcyAccountAuditFileColumn("case-number","CaseNumber", 30, x=>x.CaseNumber);
		public static readonly BankruptcyAccountAuditFileColumn CreateDate = new BankruptcyAccountAuditFileColumn("create-date","CreateDate", 70, x=>x.CreateDate.DisplayAs_9_23_1976());
		public static readonly BankruptcyAccountAuditFileColumn DateFiled = new BankruptcyAccountAuditFileColumn("date-filed","DateFiled", 90, x=>x.DateFiled.DisplayAs_9_23_1976());

		private BankruptcyAccountAuditFileColumn(string key, string csvColumnHeader, int outputOrder, Func<AccountBankruptcyAuditEntry, string> getValue)
		{
			CsvColumnHeader = csvColumnHeader;
			OutputOrder = outputOrder;
			GetValue = getValue;
			Add(key, this);
		}
		public string CsvColumnHeader { get; }
		public int OutputOrder { get; }
		public Func<AccountBankruptcyAuditEntry, string> GetValue { get; }
	}

}