using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SelectedEFilingCodes
    {
        public string CaseCategoryCode { get; set; }
        public string CaseTypeCode { get; set; }
        public int CodeId { get; set; }
        public bool CompareNameOnly { get; set; }
        public bool ConfigureCourts { get; set; }
        public int CountyId { get; set; }
        public string CourtCode { get; set; }
        public string EFileTexasConfigurationType { get; set; }
        public string FilingCode { get; set; }
        public CodeWithTypeModel FilingCodeConfiguration { get; set; }
        public string FilingType { get; set; }
        public CodeWithTypeModel PartyConfiguration { get; set; }
        public int? StateCourtId { get; set; }
        public List<int> StateCourtIds { get; set; } = new List<int>();
        public int LegalDocumentId { get; set; }
        public bool IsSubsequentCourtConfigurationPage { get; set; }
    }
}