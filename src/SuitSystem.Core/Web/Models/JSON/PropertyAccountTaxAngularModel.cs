using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PropertyAccountTaxAngularModel
    {
        public string AccountNumber { get; set; }
        public DateTime? DataLoadDate { get; set; }
        public string LastUpdateDate { get; set; }
        public string EnterpriseAccountNumber { get; set; }
        public string JurisdictionKey { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public int Id { get; set; }
        public IList<TaxRecordTaxAngularModel> TaxRecords { get; set; } = new List<TaxRecordTaxAngularModel>();
        public bool CanUpdateTaxes { get; set; }
        public AlertMessage Message { get; set; } = new AlertMessage();
        public string JurisdictionDescription { get; set; }
    }
}