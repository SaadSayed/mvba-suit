using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using TexasCourtFiling.Domain.eFileTexas;

namespace SuitSystem.Core.Service.eFileTexas.Model
{
    [Serializable]
    public class EFileTexasCase : IEFileTexasCase
    {
        public int CaseFilingId { get; set; }
        public int SubmittedBy { get; set; }
        public DateTime DateQueued { get; set; }
        public string CaseCategoryCode { get; set; }
        public string CaseTypeCode { get; set; }
        public IList<IParty> CoPlaintiffs { get; set; } = new List<IParty>();
        public string CourtCode { get; set; }
        public IList<IDefendant> Defendants { get; } = new List<IDefendant>();
        public IList<ICaseFiling> Filings { get; set; } = new List<ICaseFiling>();
        public string FilerIdentification { get; set; }
        public string FilerTypeCode { get; set; }
        [CanBeNull]
        public IParty FilingParty { get; set; }
        public IList<IParty> Intervenors { get; } = new List<IParty>();
        public IAttorney LeadAttorney { get; set; }
        public IPayment Payment { get; set; }
        public IList<IParty> Plaintiffs { get; } = new List<IParty>();
        public string UniqueId { get; set; }
        public string CaseTitle { get; set; }
        public string CaseTrackingGuid { get; set; }
        public ElectronicServiceInfo[] ElectronicServiceInfo { get; set; }
        public string[] RemedyCodes { get; set; }
        public string DamageAmountCode { get; set; }
        public string DocketId { get; set; }
        public bool IsSubsequentFiling { get; set; } // used in ulp
    }
}