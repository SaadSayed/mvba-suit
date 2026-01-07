using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CountyModel : IHaveMessage, IHaveAlert, IHaveValidation
    {
        public int CountyNumber { get; set; }
        public string DisplayCountyNumber { get; set; }
        public string CountySeat { get; set; }
        public EFilingConfigurationModel EFilingConfig { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public SemanticDropDownListModel SalesOfficer { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel ServiceOfficer { get; set; } = new SemanticDropDownListModel();
        public string TaxMasterName { get; set; }
        public string TaxMasterTitle { get; set; }
        public DropDownListModel FederalAttorney { get; set; } = new DropDownListModel();

        public int NumberOfCitations { get; set; }
        public bool OutOfCountyPostage { get; set; }
        public bool CertifiedMailInStatePostage { get; set; }
        public bool CertifiedMailOutOfStatePostage { get; set; }
        public string SuitProcessingInstructions { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}