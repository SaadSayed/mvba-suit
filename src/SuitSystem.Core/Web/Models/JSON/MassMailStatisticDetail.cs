using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class MassMailStatisticDetail
    {
        private int _letterCount;
        public string CalcMonthYear { get; set; }
        public string JurisdictionName { get; set; }
        public int LetterCount
        {
            get => _letterCount == 0 ? PropertyCount : _letterCount;
            set => _letterCount = value;
        }
        public string LetterCountWithCommas => LetterCount.ToString("N0");
        public string LetterDate { get; set; }
        public string LetterTypeName { get; set; }
        public int PropertyCount { get; set; }
        public string PropertyCountWithCommas => PropertyCount.ToString("N0");
        public string RunType { get; set; }
        public string SubjurisdictionName { get; set; }
        public decimal TotalBaseTax { get; set; }
        public string TotalBaseTaxAsDollarValue => TotalBaseTax.FormatAsDollarValue();
        public decimal TotalCalculatedTax { get; set; }
        public string TotalCalculatedTaxAsDollarValue => TotalCalculatedTax.FormatAsDollarValue();
        public string TransactionDate { get; set; }
        public string WorkOrderNumber { get; set; }
    }
}