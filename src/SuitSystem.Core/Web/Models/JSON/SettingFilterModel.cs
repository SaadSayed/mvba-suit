using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SettingFilterModel
    {
        public DropDownListModel County { get; set; } = new DropDownListModel();
        public DropDownListModel Court { get; set; } = new DropDownListModel();
        public SemanticDropDownListModel SettingType { get; set; } = new SemanticDropDownListModel();
        public DropDownListModel Year { get; set; } = new DropDownListModel();
        public DropDownListModel Month { get; set; } = new DropDownListModel();
    }
    public class SettingFilterComponentModel : IAmValidatable
    {
        [TsNull, CanBeNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithId County { get; set; }
        [TsNull, CanBeNull, ValidationType(typeof(StateCourt)), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithId Court { get; set; }
        [TsNull, CanBeNull, ValidationType(typeof(SettingType))]
        public DropDownListRequestModelHavingSelectedValueWithKey SettingType { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithId Year { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithId Month { get; set; }
    }
}