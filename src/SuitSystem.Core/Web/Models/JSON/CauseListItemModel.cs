using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CauseListItemModel : IHaveAlert
    {
        public string Id { get; set; }
        public string ControlNumber { get; set; }
        [RequiresNonNullValueForPersistence]
        public string CauseNumber { get; set; }
        public bool Inactive { get; set; }
        [RequiresNonNullValueForPersistence]
        public DateTime? FileDate { get; set; }
        [RequiresNonNullValueForPersistence]
        public KeyValue CourtType { get; set; } = new KeyValue();
        [RequiresNonNullValueForPersistence]
        public DropDownListModel CourtNumber { get; set; } = new DropDownListModel();
        public string DefendantStyling { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }

    public class CauseListItemUpdateModel : IAmValidatable // subset of CauseListItemModel
    {
        [TsNotNull, NotNull, ValidationType(typeof(Case))]
        public string Id { get; set; } = "";
        // public string ControlNumber { get; set; }
        [TsNull, CanBeNull]
        public string CauseNumber { get; set; }
        public bool Inactive { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string FileDate { get; set; }
        [TsNull, CanBeNull, ValidationType(typeof(CourtType))]
        public SelectedValueWithKey CourtType { get; set; }
        [TsNull, CanBeNull] // checked elsewhere otherwise not displayed on the row, ValidationType(typeof(StateCourt))]
        public DropDownListRequestModelHavingSelectedValueWithId CourtNumber { get; set; }
    }
}