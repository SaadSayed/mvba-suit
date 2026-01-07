namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class MvbaHomeModel : IHaveAlert
    {
        public string SystemName { get; set; }
        public string CompanyName { get; set; }
        public int CurrentYear { get; set; }
        public string BuildNumber { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}