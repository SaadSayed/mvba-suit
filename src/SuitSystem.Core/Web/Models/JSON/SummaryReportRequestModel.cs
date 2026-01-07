using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SummaryReportRequestModel : IHaveAlert
    {
        public DateTime? EventDateFrom { get; set; }
        public DateTime? EventDateTo { get; set; }
        public MultiSelectModel Jurisdiction { get; set; } = new MultiSelectModel();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}