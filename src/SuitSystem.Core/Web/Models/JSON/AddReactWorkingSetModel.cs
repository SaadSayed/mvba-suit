using System;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface, TsIgnoreBase]
    public class AddReactWorkingSetModel : IHaveValidation
    {
        [RequiresNonNullValueForPersistence]
        public string Name { get; set; }
        [RequiresNonNullValueForPersistence]
        public SemanticDropDownListModel WorkingSetType { get; set; } = new SemanticDropDownListModel();
        public string SelectedWorkingSetType { get; set; }
        public SemanticDropDownListModel SettingType { get; set; } = new SemanticDropDownListModel();
        public string SelectedSettingType { get; set; }
        public DateTime? SaleDate { get; set; }
        public DateTime? SettingDate { get; set; }
        public string SettingTime { get; set; }
        public DropDownListModel County { get; set; } = new DropDownListModel();
        public string SelectedCounty { get; set; }
        public SemanticDropDownListModel CourtType { get; set; } = new SemanticDropDownListModel();
        public DropDownListModel CourtNumber { get; set; } = new DropDownListModel();
        public SemanticDropDownListModel SettingLocation { get; set; } = new SemanticDropDownListModel();
        public string SelectedCourtType { get; set; }
        public string SelectedCourtNumber { get; set; }
        public string SelectedSettingLocation { get; set; }
        public string OtherLocation { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }
}