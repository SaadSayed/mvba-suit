using System.Collections.Generic;

namespace SuitSystem.Core.Service
{
    public class CalculatedAmountsDue
    {
        public decimal BaseTax { get; set; }
        public decimal TotalDue { get; set; }
        public List<int> YearsDue { get; set; }
    }
}