namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CourtsForCountyByIdModel : CourtsForCountyResultModel
    {
        public CourtsForCountyByIdModel()
        {
            CourtNumber = new DropDownListModel();
        }

        public int SelectedCountyId { get; set; }
        public string SelectedCourtType { get; set; }
    }
}