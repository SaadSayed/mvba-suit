using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [Serializable]
    public class AccountHoldInfo
    {
        public string JurisdictionKey { get; set; }
        public string AccountNumber { get; set; }
        public string HoldKey { get; set; }
        public string HoldDescription { get; set; }
        public string HoldDateStr { get; set; }
        public string HoldUser { get; set; }
        public decimal BaseTax { get; set; }
        public string YearsDue { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
    }
}