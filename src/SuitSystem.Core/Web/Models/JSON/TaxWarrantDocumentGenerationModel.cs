using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TaxWarrantDocumentGenerationModel : IHaveValidation, IHaveAlert
    {
        public bool HasTaxCalculationMonthAndYear { get; set; }
        public DropDownListModel TaxCalculationMonth { get; set; }
        public int? TaxCalculationYear { get; set; }
        [RequiresNonNullValueForPersistence]
        public DropDownListModel SigningAttorney { get; set; } = new DropDownListModel();
        public bool HasSigningAttorney { get; set; }
        public DropDownListModel SignDay { get; set; }
        public SemanticDropDownListModel SignMonth { get; set; }
        public int? SignYear { get; set; }
        public bool HasSignDayMonthYear { get; set; }

        public DropDownListModel SeizureDay { get; set; }
        public SemanticDropDownListModel SeizureMonth { get; set; }
        public int? SeizureYear { get; set; }
        public bool HasSeizureDate { get; set; }
        public DropDownListModel IssueDay { get; set; }
        public SemanticDropDownListModel IssueMonth { get; set; }
        public int? IssueYear { get; set; }
        public bool HasIssueDate { get; set; }

        public bool HasSaleDate { get; set; }
        public DropDownListModel SaleDay { get; set; }
        public SemanticDropDownListModel SaleMonth { get; set; } = new SemanticDropDownListModel();
        public int? SaleYear { get; set; }

        public string SaleTime { get; set; }
        public string IssueTime { get; set; }
        public string SubjectPremises { get; set; }
        public string DeputyName { get; set; }
        public DropDownListModel SaleOfficer { get; set; } = new DropDownListModel();

        public bool IncludeSignature { get; set; }
        public bool GenerateTaxSchedule { get; set; }
        public bool HasOptionToGenerateTaxSchedule { get; set; }
        public bool HasOptionToIncludeSignature { get; set; }

        public List<KeyValue> DefendantsForNotice { get; set; } = new List<KeyValue>();
        public List<KeyValue> Tracts { get; set; } = new List<KeyValue>();
        public bool HasOrderedCases { get; set; }
        public List<OrderedCaseModel> OrderedCases { get; set; } = new List<OrderedCaseModel>();
        public bool HasSelectedDefendantsForNotice { get; set; }
        public bool HasSelectedTracts { get; set; }
        public bool HasOptionToGenerateWithoutDocuments { get; set; }
        public bool HasSubjectPremises { get; set; }
        public bool HasIssueTime { get; set; }
        public bool HasSaleOfficerAndDeputy { get; set; }
        public bool HasSaleTime { get; set; }
        public bool GenerateWithoutDocuments { get; set; }
        public DocumentGenerationAngularModel DocumentGeneration { get; set; } = new DocumentGenerationAngularModel();
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}