using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class DocumentsModel : BaseJsonEditModel
    {
        [RequiresNonNullValueForPersistence]
        public List<KeyValue> Documents { get; set; } = new List<KeyValue>();
        public string ControlNumber { get; set; }
    }
}