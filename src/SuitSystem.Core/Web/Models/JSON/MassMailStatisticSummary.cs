using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class MassMailStatisticSummary
    {
        private int _letterCount;
        public string JurisdictionName { get; set; }
        public string SubjurisdictionName { get; set; }
        public string LetterTypeName { get; set; }
        public int PropertyCount { get; set; }
        public string PropertyCountWithCommas => PropertyCount.ToString("N0");
        public decimal TotalBaseTax { get; set; }
        public string TotalBaseTaxAsDollarValue => TotalBaseTax.FormatAsDollarValue();
        public decimal TotalCalculatedTax { get; set; }
        public string TotalCalculatedTaxAsDollarValue => TotalCalculatedTax.FormatAsDollarValue();
        public int LetterCount
        {
            get => _letterCount == 0 ? PropertyCount : _letterCount;
            set => _letterCount = value;
        }
        public string LetterCountWithCommas => LetterCount.ToString("N0");
    }
}