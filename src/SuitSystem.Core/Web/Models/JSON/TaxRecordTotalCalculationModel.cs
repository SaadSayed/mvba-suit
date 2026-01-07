using System.Collections.Generic;

using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TaxRecordTotalCalculationModel : IHaveAlert
    {
        public string CalculateForTaxYears { get; set; }
        public int PropertyAccountId { get; set; }
        public List<CalculatedTaxRecordModel> SubTotals { get; set; } = new List<CalculatedTaxRecordModel>();
        public int TaxCalculationMonth { get; set; }
        public int TaxCalculationYear { get; set; }
        public List<int> TaxYears
        {
            get
            {
                if (string.IsNullOrEmpty(CalculateForTaxYears))
                {
                    return new List<int>();
                }

                var results = new List<int>();
                CalculateForTaxYears.Split(',').ForEach(x =>
                {
                    if (int.TryParse(x, out var result))
                    {
                        results.Add(result);
                    }
                });
                return results;
            }
        }
        public CalculatedTaxRecordModel Total { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}