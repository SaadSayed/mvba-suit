using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadLegalDescriptionDifferencesModel
    {
        public List<DataloadAccountNumberEnterprisePropertyAccountIdModel> AccountNumbers { get; set; } = new List<DataloadAccountNumberEnterprisePropertyAccountIdModel>();
        public string ExistingLegalDescription { get; set; }
        public string LegalDescription { get; set; }
        public string SubjurisdictionCode { get; set; }
        public string TaxYear { get; set; }
    }
}