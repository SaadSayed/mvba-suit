using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class AlertMessage
    {
        [TsNotNull, NotNull]
        public string Message { get; set; } = "";
        [TsNotNull, NotNull]
        public string MessageType { get; set; } = "";
    }
}