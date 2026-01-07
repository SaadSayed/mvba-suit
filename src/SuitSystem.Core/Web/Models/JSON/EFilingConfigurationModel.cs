using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EFilingConfigurationModel : IHaveAlert
    {
        public EFileTexasModel CaseCategory { get; set; } = new EFileTexasModel();
        public EFileTexasModels CaseTypes { get; set; } = new EFileTexasModels();
        public int CountyId { get; set; }
        public int? StateCourtId { get; set; }
        public bool ConfigureCourts { get; set; }

        public EFileTexasModel CourtCode { get; set; } = new EFileTexasModel();
        public EFileTexasModelWithType DamageAmountType { get; set; } = new EFileTexasModelWithType();
        public bool EFilingEnabled { get; set; }
        public bool EFilingLinkEnabled { get; set; }
        public bool CapitalizePartyNamesAndAddressesWhenFiling { get; set; }
        public bool RemovePunctuationFromPartyNamesAndAddressesWhenFiling { get; set; }
        public bool RemovePunctuationForCauseNumberSearch { get; set; }
        public EFileTexasModel FilerType { get; set; } = new EFileTexasModel();
        public string FilingType { get; set; }
        public EFileTexasModel RemedyType { get; set; } = new EFileTexasModel();
        public List<int> StateCourtIds { get; set; } = new List<int>();
        public EFileTexasModelWithType SuitFilingType { get; set; } = new EFileTexasModelWithType();
        public EFileTexasModelWithType SuitPartyType { get; set; } = new EFileTexasModelWithType();
        public EFileTexasModelWithType TaxWarrantFilingType { get; set; } = new EFileTexasModelWithType();
        public EFileTexasModelWithType TaxWarrantPartyType { get; set; } = new EFileTexasModelWithType();
        public SemanticDropDownListModel PaymentAccount { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
        public DropDownListModel EFilingApi { get; set; } = new DropDownListModel();
    }
}