using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TractTaxAngularModel
    {
        public string AccountNumber { get; set; }
        public string LegalDescription { get; set; }
        public string Description { get; set; }
        public IList<PropertyAccountTaxAngularModel> PropertyAccounts { get; set; } = new List<PropertyAccountTaxAngularModel>();
        public bool CanUpdateTaxes { get; set; }
    }
}