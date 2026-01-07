using System;
using System.Collections.Generic;
using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class AccountAuditSearchIndex : AbstractIndexCreationTask<EnterprisePropertyAccount, AccountAuditSearchIndexRow>
	{
		public AccountAuditSearchIndex()
		{
			Map = accounts =>
				from account in accounts
				select new AccountAuditSearchIndexRow
				{
					// alphabetical
					AccountNumber = account.AccountNumber,
					ClientBankruptcyCaseNumber = account.ClientBankruptcyCaseNumber,
					ClientJudgmentDate = account.ClientJudgmentDate,
					ClientSuitCauseNumber = account.ClientSuitCauseNumber,
					EarliestDelinquencyDate = account.TaxRecords.Min(x=>x.DelinquencyDate),
					EnterprisePropertyAccountId = account.EnterprisePropertyAccountId,
					GeoNumber = account.GeoNumber,
					Holds = account.HoldKeys,
					Id = account.Id,
					JurisdictionKey = account.JurisdictionKey,
					LegalDescription = account.LegalDescription,
					MvbaBankruptcyCaseNumber = account.MvbaBankruptcyCaseNumber,
					MvbaJudgmentDate = account.MvbaJudgmentDate,
					MvbaSuitCauseNumber = account.MvbaSuitCauseNumber,
					SuitInformationSource = account.SuitInformationSource
                };
			StoreAllFields(FieldStorage.Yes);
		}
	}

	public interface IHaveSuitAccountAuditFields
	{
		DateTime? ClientJudgmentDate { get; }
		DateTime? EarliestDelinquencyDate { get; }
		DateTime? MvbaJudgmentDate { get; }
		string AccountNumber { get; }
		string ClientSuitCauseNumber { get; }
		string EnterprisePropertyAccountId { get; }
		string Id { get; }
		string JurisdictionKey { get; }
		string MvbaSuitCauseNumber { get; }
		string SuitInformationSource { get; }
	}

	public class AccountAuditSearchIndexRow : IHaveSuitAccountAuditFields
	{
		public DateTime? ClientJudgmentDate { get; set; }
		public DateTime? EarliestDelinquencyDate { get; set; }
		public DateTime? MvbaJudgmentDate { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public List<string> Holds { get; set; }
		public string AccountNumber { get; set; }
		public string ClientBankruptcyCaseNumber { get; set; }
		public string ClientSuitCauseNumber { get; set; }
		public string EnterprisePropertyAccountId { get; set; }
		public string GeoNumber { get; set; }
		public string Id { get; set; }
		public string JurisdictionKey { get; set; }
		public string LegalDescription { get; set; }
		public string MvbaBankruptcyCaseNumber { get; set; }
		public string MvbaSuitCauseNumber { get; set; }
		public string SuitInformationSource { get; set; }
    }
}