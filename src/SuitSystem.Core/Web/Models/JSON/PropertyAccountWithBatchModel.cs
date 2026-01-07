using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PropertyAccountWithBatchModel
    {
        [System.Diagnostics.DebuggerStepThrough]
        public PropertyAccountWithBatchModel(string propertyAccountKey, List<string> batches)
        {
            PropertyAccountKey = propertyAccountKey;
            Batches = batches;
        }

        public string PropertyAccountKey { get; set; }
        public List<string> Batches { get; set; }
    }
}