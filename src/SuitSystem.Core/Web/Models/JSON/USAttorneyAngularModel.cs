namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class USAttorneyAngularModel : IHaveValidation, IHaveAlert
    {
        public AngularUsAddressModel Address { get; set; } = new AngularUsAddressModel();
        public DropDownListModel CourtDistrict { get; set; } = new DropDownListModel();
        public string CourtDivision { get; set; }
        public int Id { get; set; }
        public bool CanDownloadLabel { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}