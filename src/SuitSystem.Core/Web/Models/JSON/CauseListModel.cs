using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CauseListModel : IHaveAlert, IHaveValidation
    {
        public List<CauseListItemModel> Items { get; set; } = new List<CauseListItemModel>();
        public bool HasRowErrors { get; set; }
        public string PlaintiffStyling { get; set; }
        public KeyValue FilingCounty { get; set; } = new KeyValue();
        public string CauseListControlNumber { get; set; }
        public IList<KeyValue> CourtTypes { get; set; } = new List<KeyValue>();
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }
}