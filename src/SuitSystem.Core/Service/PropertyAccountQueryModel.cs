using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Service
{
    public class PropertyAccountQueryModel
    {
        public string EnterprisePropertyAccountId { get; set; }
        public int JurisdictionId { get; set; }
        public int TaxCalculationMonth { get; set; }
        public int TaxCalculationYear { get; set; }
        public int? AddTaxYear { get; set; }
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PageNumber { get; set; }
        public bool CurrentCalculationDue { get; set; }
        public string AccountNumber { get; set; }
        public string GeoNumber { get; set; }
        public string Name { get; set; }
        public bool IncludeZeroDue { get; set; }
        public int? PropertyAccountCount { get; set; }
    }
}