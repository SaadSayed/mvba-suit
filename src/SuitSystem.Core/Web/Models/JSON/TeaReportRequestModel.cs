namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TeaReportRequestModel : IHaveAlert, IHaveValidation
    {
        public MultiSelectModel County { get; set; } = new MultiSelectModel();
        public MultiSelectModel SchoolDistrict { get; set; } = new MultiSelectModel();
        public int? Year { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}