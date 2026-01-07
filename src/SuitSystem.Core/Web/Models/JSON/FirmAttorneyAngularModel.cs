namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class FirmAttorneyAngularModel : BaseJsonEditModel, IReferenceFirmAttorneyResponseModel
    {
        public DropDownListModel Firm { get; set; }
        public DropDownListModel FirmLocation { get; set; }

        public string Name { get; set; }
        public string BarNumber { get; set; }
        public string EmailAddress { get; set; }
        public bool Inactive { get; set; }
        public string SelectedFirm { get; set; }
        public string SelectedFirmLocation { get; set; }
    }
}