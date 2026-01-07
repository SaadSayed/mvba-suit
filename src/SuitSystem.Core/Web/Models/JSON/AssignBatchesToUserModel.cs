using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class AssignBatchesToUserModel : IHaveAlert, IHaveValidation
    {
        // ReSharper disable once CollectionNeverUpdated.Global
        public List<string> BatchIds { get; set; } = new List<string>();
        [RequiresNonNullValueForPersistence]
        public DropDownListModel User { get; set; }
        public string Comment { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }
}