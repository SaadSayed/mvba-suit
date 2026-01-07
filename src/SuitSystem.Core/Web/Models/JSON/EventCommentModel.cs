using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class EventCommentModel
    {
        public string Comment { get; set; }
        public string TransactionDate { get; set; }
    }
}