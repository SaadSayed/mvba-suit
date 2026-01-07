using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyCaseEditAngularModel : IHaveAlert, IHaveValidation
    {
        public SemanticDropDownListModel CourtState { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel CourtDistrict { get; set; } = new SemanticDropDownListModel();
        public DropDownListModel CourtDivision { get; set; } = new DropDownListModel();
        public SemanticDropDownListModel Asset { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel ChapterType { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel Status { get; set; } = new SemanticDropDownListModel();
        public DropDownListModel SigningAttorney { get; set; } = new DropDownListModel();
        public string CaseNumber { get; set; }
        public DateTime? ChapterConversionDate { get; set; }
        public DateTime? DateFiled { get; set; }
        public string Id { get; set; }
        public string PacerSummary { get; set; }
        public DateTime? StatusDate { get; set; }
        public string CaseAlert { get; set; }
        public string Judge { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }
}