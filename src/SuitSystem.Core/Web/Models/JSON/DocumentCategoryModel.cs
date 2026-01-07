using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DocumentCategoryModel
    {
        public KeyValue Category { get; set; }
        public List<DocumentSelectionModel> Documents { get; set; }
        public bool EnableConditionalSelection { get; set; }
        public string DisplaySelection { get; set; }
        public string GenerateSelection { get; set; }
    }
}