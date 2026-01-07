using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class WorkOrderListItemModel
    {
        public string LetterTemplate { get; set; }
        public string RequestDate { get; set; }
        public string Status { get; set; }
        public string Requester { get; set; }
        public string JurisdictionCode { get; set; }
        public string Id { get; set; }
        [TsNull, CanBeNull]
        public string LetterDate { get; set; }
        public string LetterTemplateName { get; set; }
        public string JurisdictionName { get; set; }
        public int LetterCount { get; set; }
        public int PropertyCount { get; set; }
        [TsNull, CanBeNull]
        public string EventId { get; set; }
    }
}