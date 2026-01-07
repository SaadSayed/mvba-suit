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
	public sealed class AuditAccountBankruptcyMissingTpaEpaIdReferences : RequestHandler<AuditAccountBankruptcyMissingTpaEpaIdReferences.Request, AuditAccountBankruptcyMissingTpaEpaIdReferencesResult>
	{
		private readonly IMediator _mediator;
		private readonly IRepository _repository;
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public AuditAccountBankruptcyMissingTpaEpaIdReferences(
			IMediator mediator,
			IRepository repository,
			IRavenDbRepository ravenDbRepository)
		{
			_mediator = mediator;
			_repository = repository;
			_ravenDbRepository = ravenDbRepository;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<AuditAccountBankruptcyMissingTpaEpaIdReferencesResult>
		{

		}

		protected override AuditAccountBankruptcyMissingTpaEpaIdReferencesResult Handle(Request request)
		{

			var result = new AuditAccountBankruptcyMissingTpaEpaIdReferencesResult();
				
			var problemAccounts = ProcessAccounts(result);
			result.OutputFile = WriteProblemAccounts(problemAccounts);

			return result;
		}

		private string WriteProblemAccounts(IEnumerable<AccountBankruptcyMissingTpaEpaIdAuditEntry> accounts)
		{
			var columnsInOrder = BankruptcyAccountMissingTpaEpaIdAuditFileColumn.GetAll().OrderBy(x => x.OutputOrder).ToList();
			var columnHeaders = columnsInOrder.Select(x=>x.CsvColumnHeader).ToArray();
			var records = accounts
				.OrderBy(x => x.JurisdictionKey)
				.ThenBy(x => x.AccountNumber)
				.Select(x => new Record( columnsInOrder.Select(y=>y.GetValue(x)).ToArray(),
				columnHeaders))
				.ToList();

			var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records, "bankruptcy_account_audit_MissingTpaEpaId_" + _mediator.CurrentDateTime().ToString("yyyyMMdd.HHmmss") + ".csv")).Result;
			return outputFilePath;
		}

		private IEnumerable<AccountBankruptcyMissingTpaEpaIdAuditEntry> ProcessAccounts(AuditAccountBankruptcyMissingTpaEpaIdReferencesResult result)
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

				var bankruptcyAccountSeen = new HashSet<string>();
				var tractPropertyAccounts = _repository.ExecuteRawSqlQuery(new BankruptcyAccountReferencesRawSqlQuery(jurisdiction.Key));
				var accountBankruptcyMissingTpaEpaIdAuditEntries = tractPropertyAccounts
					.Select(GetAuditEntry)
					.Where(x=>x.TpaEnterprisePropertyAccountId is null)
					.GroupBy(x=>PropertyAccount.TryCreateEnterprisePropertyAccountId(x.JurisdictionKey, StripAccountNumber(x.AccountNumber)));
				foreach (var items in accountBankruptcyMissingTpaEpaIdAuditEntries)
				{
					var bankruptcies = items
						.OrderBy(x => x.Inactive ? 1 : 0)
						.ThenByDescending(x => x.DateFiled)
						.ToList();
					var item = bankruptcies.First();
					result.TractPropertyAccountCount++;
					var syntheticTpaEpaId = items.Key;

					if (syntheticTpaEpaId is null || syntheticTpaEpaId.Length == 0)
					{
						item.Issues.Add("Missing account number on the tract.");
						continue;
					}

					if (!bankruptcyAccountSeen.Add(syntheticTpaEpaId + item.CaseNumber))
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

					CheckForCaseNumberMismatch(linkedAccount, item);

					yield return item; // all accounts that can be matched
				}
			}

            yield break;

            string StripAccountNumber(string an)
            {
                var start = "";
                if (an is null || an.Length == 0)
                    return start;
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

		private static AccountBankruptcyMissingTpaEpaIdAuditEntry GetAuditEntry(Record first)
		{
			var item = new AccountBankruptcyMissingTpaEpaIdAuditEntry
			{
				CaseId = first.GetField<string>(nameof(AccountBankruptcyAuditEntry.CaseId)).ToInt32(),
				CaseNumber = first.GetField<string>(nameof(AccountBankruptcyMissingTpaEpaIdAuditEntry.CaseNumber)),
				TpaEnterprisePropertyAccountId = first.GetField<string>(nameof(AccountBankruptcyAuditEntry.TpaEnterprisePropertyAccountId)).EmptyToNull(),
				AccountNumber = first.GetField<string>(nameof(AccountBankruptcyAuditEntry.AccountNumber)),
				Inactive = first.GetField<string>("Inactives") != "0", // could be 0, 1, 2, or 3
				JurisdictionKey = first.GetField<string>("JurisdictionCode")
			};
			if (DateTime.TryParse(first.GetField<string>(nameof(AccountBankruptcyAuditEntry.CreateDate)), out var dateCreated))
			{
				item.DateCreated = dateCreated;
			}

			if (DateTime.TryParse(first.GetField<string>(nameof(AccountBankruptcyAuditEntry.DateFiled)), out var fileDate))
			{
				item.DateFiled = fileDate;
			}

			return item;
		}

		private static void CheckForCaseNumberMismatch(AccountAuditSearchIndexRow dataloadAccount, AccountBankruptcyMissingTpaEpaIdAuditEntry auditEntry)
		{
			auditEntry.MvbaBankruptcyCaseNumber = dataloadAccount.MvbaBankruptcyCaseNumber;
			auditEntry.ClientBankruptcyCaseNumber = dataloadAccount.ClientBankruptcyCaseNumber;
			if (string.IsNullOrEmpty(auditEntry.MvbaBankruptcyCaseNumber))
			{
				if (auditEntry.Inactive)
				{
					return; // case or tract or tpa is inactive and not referenced in the account, no problem
				}

				auditEntry.Issues.Add("Dataload account does not have the MVBA Bankruptcy case number.");

				return;
			}

			if (!auditEntry.MvbaBankruptcyCaseNumber.Equals(auditEntry.ClientBankruptcyCaseNumber, StringComparison.CurrentCultureIgnoreCase))
			{
				if (auditEntry.Inactive)
				{
					auditEntry.Issues.Add("Dataload account MVBA Bankruptcy case number should be blank b/c the account is inactive in the Bankruptcy.");
				}
				else if (!string.IsNullOrEmpty(auditEntry.ClientBankruptcyCaseNumber))
				{
					auditEntry.Issues.Add("Wrong MVBA Bankruptcy case number.");
				}
			}
		}
    }

	public class AuditAccountBankruptcyMissingTpaEpaIdReferencesResult
	{
		public int TractPropertyAccountCount { get;set; }
		public int DataloadAccountCount { get;set; }
		public string OutputFile { get;set; }
	}

	public class AccountBankruptcyMissingTpaEpaIdAuditEntry
	{
        public string CaseNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int CaseId { get; set; }
		public DateTime? DateCreated { get; set; }
		public bool Inactive { get; set; }
		public string AccountKey => EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(JurisdictionKey, AccountNumber);
		public string AccountNumber { get; set; }
		public List<string> Issues { get;set; } = new List<string>();
        public DateTime? DateFiled { get; set; }
		public string JurisdictionKey { get; set; }
		public string ClientBankruptcyCaseNumber { get; set; }
		public string MvbaBankruptcyCaseNumber { get; set; }
		public string TpaEnterprisePropertyAccountId;
	}

    public class BankruptcyAccountMissingTpaEpaIdAuditFileColumn : NamedConstant<BankruptcyAccountMissingTpaEpaIdAuditFileColumn>
	{
		public static readonly BankruptcyAccountMissingTpaEpaIdAuditFileColumn JurisdictionKey = new BankruptcyAccountMissingTpaEpaIdAuditFileColumn("jurisdiction-key","Jurisdiction", 0, x=>x.JurisdictionKey);
		public static readonly BankruptcyAccountMissingTpaEpaIdAuditFileColumn AccountNumber = new BankruptcyAccountMissingTpaEpaIdAuditFileColumn("account-number","AccountNumber", 10, x=>x.AccountNumber);
		public static readonly BankruptcyAccountMissingTpaEpaIdAuditFileColumn EnterprisePropertyAccountId = new BankruptcyAccountMissingTpaEpaIdAuditFileColumn("epa","EnterprisePropertyAccountId", 12, x=>PropertyAccount.TryCreateEnterprisePropertyAccountId(x.JurisdictionKey,x.AccountNumber));
		public static readonly BankruptcyAccountMissingTpaEpaIdAuditFileColumn MvbaBankruptcyCaseNumber = new BankruptcyAccountMissingTpaEpaIdAuditFileColumn("mvba-bankruptcy-case-number","AccountMvbaBankruptcyCaseNumber", 14, x=>x.MvbaBankruptcyCaseNumber);
		public static readonly BankruptcyAccountMissingTpaEpaIdAuditFileColumn ClientBankruptcyCaseNumber = new BankruptcyAccountMissingTpaEpaIdAuditFileColumn("client-bankruptcy-case-number","AccountClientBankruptcyCaseNumber", 15, x=>x.ClientBankruptcyCaseNumber);
		public static readonly BankruptcyAccountMissingTpaEpaIdAuditFileColumn Issues = new BankruptcyAccountMissingTpaEpaIdAuditFileColumn("issues","Issues", 15, x=>x.Issues.Join(";").Replace(".;",";"));
		public static readonly BankruptcyAccountMissingTpaEpaIdAuditFileColumn CreateDate = new BankruptcyAccountMissingTpaEpaIdAuditFileColumn("create-date","CreateDate", 70, x=>x.DateCreated.DisplayAs_9_23_1976());
		public static readonly BankruptcyAccountMissingTpaEpaIdAuditFileColumn DateFiled = new BankruptcyAccountMissingTpaEpaIdAuditFileColumn("date-filed","DateFiled", 90, x=>x.DateFiled.DisplayAs_9_23_1976());

		private BankruptcyAccountMissingTpaEpaIdAuditFileColumn(string key, string csvColumnHeader, int outputOrder, Func<AccountBankruptcyMissingTpaEpaIdAuditEntry, string> getValue)
		{
			CsvColumnHeader = csvColumnHeader;
			OutputOrder = outputOrder;
			GetValue = getValue;
			Add(key, this);
		}
		public string CsvColumnHeader { get; }
		public int OutputOrder { get; }
		public Func<AccountBankruptcyMissingTpaEpaIdAuditEntry, string> GetValue { get; }
	}

}