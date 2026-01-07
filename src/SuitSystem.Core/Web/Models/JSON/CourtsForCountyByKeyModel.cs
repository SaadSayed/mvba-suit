namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CourtsForCountyByKeyModel : CourtsForCountyResultModel
    {
        public string SelectedCountyKey { get; set; }
        public string SelectedCourtType { get; set; }
    }
}