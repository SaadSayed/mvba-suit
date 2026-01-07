namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CourtsForCountyResultModel : IHaveAlert
    {
        public DropDownListModel CourtNumber { get; set; } = new DropDownListModel();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}