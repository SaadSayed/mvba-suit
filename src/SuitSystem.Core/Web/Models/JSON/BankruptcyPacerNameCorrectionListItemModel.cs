using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [ExportTsInterface]
    public class BankruptcyPacerNameCorrectionListItemModel
    {
        public string Id { get; set; }
        public string CorrectedName { get; set; }
        public string PacerName { get; set; }
    }
}