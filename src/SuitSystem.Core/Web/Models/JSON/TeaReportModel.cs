using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TeaReportModel : IHaveAlert
    {
        public KeyValue SchoolDistrict { get; set; }
        public int Year { get; set; }
        public bool Inactive { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}