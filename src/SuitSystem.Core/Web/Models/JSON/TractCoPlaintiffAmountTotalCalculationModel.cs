using System.Collections.Generic;

using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TractCoPlaintiffAmountTotalCalculationModel : IHaveAlert
    {
        public string CalculateForYears { get; set; }
        public int TractCoPlaintiffId { get; set; }
        public List<CalculatedTractCoPlaintiffAmountModel> SubTotals { get; set; } = new List<CalculatedTractCoPlaintiffAmountModel>();
        public int CalculationMonth { get; set; }
        public int CalculationYear { get; set; }
        public List<int> Years
        {
            get
            {
                if (string.IsNullOrEmpty(CalculateForYears))
                {
                    return new List<int>();
                }

                var results = new List<int>();
                CalculateForYears.Split(',').ForEach(x =>
                {
                    if (int.TryParse(x, out var result))
                    {
                        results.Add(result);
                    }
                });
                return results;
            }
        }
        public CalculatedTractCoPlaintiffAmountModel Total { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}