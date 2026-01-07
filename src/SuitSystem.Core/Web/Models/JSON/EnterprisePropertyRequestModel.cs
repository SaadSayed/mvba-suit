using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [Serializable]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EnterprisePropertyRequestModel : IHaveAlert
    {
        public IList<string> EnterprisePropertyAccountIds { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public string JurisdictionKey { get; set; }
        public DropDownListModel TaxCalculationMonth { get; set; }
        public int? TaxCalculationYear { get; set; }
        public int? AddTaxYear { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}