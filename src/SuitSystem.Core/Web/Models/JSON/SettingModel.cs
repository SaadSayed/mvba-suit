using System;
using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SettingModel : IHaveAlert, IHaveValidation
    {
        public int Id { get; set; }
        public SemanticDropDownListModel SettingType { get; set; } = new SemanticDropDownListModel();
        public string Name { get; set; }
        public DateTime? SettingDate { get; set; }
        public string SettingTime { get; set; }
        public DropDownListModel County { get; set; } = new DropDownListModel();
        public SemanticDropDownListModel SettingLocationType { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel CourtType { get; set; } = new SemanticDropDownListModel();
        public DropDownListModel CourtNumber { get; set; } = new DropDownListModel();
        public string OtherLocation { get; set; }
        public WorkingSetDetailsModel WorkingSet { get; set; } = new WorkingSetDetailsModel();
        public List<SettingCaseModel2> SettingCases { get; set; } = new List<SettingCaseModel2>();
        public List<SettingCaseModel2> WithdrawnSettingCases { get; set; } = new List<SettingCaseModel2>();
        public bool CanBeDeleted { get; set; }
        public bool CanPostJudgments { get; set; }
        public bool CanRemoveCasesFromSetting { get; set; }
        public bool CanReinstateCasesInSetting { get; set; }
        public int CaseCount { get; set; }
        public DropDownListModel SettingStatus { get; set; } = new DropDownListModel();
        public SemanticRadioButtonListModel ReasonToRemoveCaseFromSetting { get; set; } = new SemanticRadioButtonListModel();
        public DocumentSelectorModel DocumentSelectorModel { get; set; } = new DocumentSelectorModel();
        public int WithdrawnCaseCount { get; set; }
        public bool CanReverseJudgments { get; set; }
        public string EntityType { get; set; }
        public EntitySortModel CaseOrder { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SettingCasesModel : IHaveAlert
    {
        public List<SettingCaseModel2> Cases { get; set; } = new List<SettingCaseModel2>();
        public int CasesCount { get; set; }
        public int Id { get; set; }
        public WorkingSetDetailsModel WorkingSet { get; set; } = new WorkingSetDetailsModel();
        public bool HasSelectedWorkingSetToAdd { get; set; }
        public KeyValue SelectedWorkingSetToAdd { get; set; } = new KeyValue();
        public List<KeyValue> OtherWorkingSetsToAdd { get; set; } = new List<KeyValue>();

        public Alert Alert { get; set; } = Alert.Success("");
    }
}