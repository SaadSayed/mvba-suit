using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CasePropertyAccountTaxUpdateAngularModel : IHaveAlert
    {
        public string CaseId { get; set; }
        public int TaxRecordCount { get; set; }
        public IList<TractTaxAngularModel> Tracts { get; set; } = new List<TractTaxAngularModel>();
        public string CaseDetails { get; set; }
        public bool CanUpdateTaxes { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}