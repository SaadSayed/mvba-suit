using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Persistence.RavenDb;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Service.Mediator
{
    public interface IHaveSuitAuditFields
    {
        string AccountMvbaJudgmentDate { set; }
        string AccountMvbaCauseNumber { set; }
        string AccountTaxOfficeJudgmentDate { set; }
        string AccountTaxOfficeCauseNumber { set; }
        string ActiveSuitCauseNumber { get; set; }
        string ActiveSuitJudgmentDate { get; set; }
        IList<string> Comments { get; }
    }

    public class SuitAccountAuditInfo : IHaveSuitAuditFields
	{
		public SuitAccountAuditInfo()
		{
			Comments = new List<string>();
		}
		// ReSharper disable once SuggestBaseTypeForParameter
		public SuitAccountAuditInfo(Jurisdiction jurisdiction, IHaveSuitAccountAuditFields account, SuitInformation suitInformation)
		{
			JurisdictionCode = jurisdiction.JurisdictionCode;
			JurisdictionName = jurisdiction.ContractSortName;
			DataloadAccountNumber = account.AccountNumber;
			ActiveSuitCauseNumber = suitInformation.CauseNumber;
			ActiveSuitJudgmentDate = suitInformation.JudgmentDate?.ToString("M/d/yyyy");
			AccountTaxOfficeCauseNumber = account.ClientSuitCauseNumber;
			AccountMvbaCauseNumber = account.MvbaSuitCauseNumber;
			Comments = new List<string>();
		}

		public string JurisdictionCode { get; }
		public string JurisdictionName { get; }
		public string DataloadAccountNumber { get; }
		public string ActiveSuitCauseNumber { get; set; }
		public string ActiveSuitJudgmentDate { get; set; }
		public string AccountTaxOfficeCauseNumber { get; set;  }
		public string AccountTaxOfficeJudgmentDate { get; set; }
		public string AccountMvbaCauseNumber { get; set; }
		public string AccountMvbaJudgmentDate { get; set; }
		public IList<string> Comments { get; }
	}

    public class SuitInformation
    {
        [CanBeNull]
        public string CauseNumber { get; set; }
        public DateTime? JudgmentDate { get; set; }
        [CanBeNull]
        public string Comment { get; set; }
    }

}