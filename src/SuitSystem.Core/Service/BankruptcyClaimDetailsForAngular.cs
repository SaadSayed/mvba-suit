using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Xpertdoc.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Service
{
    public class BankruptcyClaimDetailsForAngular
    {
        public string BaseTax { get; set; }
        public string EventDate { get; set; }
        public bool HasClaims => TotalAmountClaimed > 0;
        public bool HasEstimatedTaxes { get; set; }
        public decimal TotalAmountClaimed { get; set; }

        public override string ToString()
        {
            return HasEstimatedTaxes ? $"{TotalAmountClaimed.FormatAsDollarValue()}*" : TotalAmountClaimed.FormatAsDollarValue();
        }
    }

    public class BankruptcyClaimDetailsForReact
    {
        public decimal BaseTax { get; set; }
        public DateTime EventDate { get; set; }
        public bool HasClaims => TotalAmountClaimed > 0;
        public bool HasEstimatedTaxes { get; set; }
        public decimal TotalAmountClaimed { get; set; }
    }

    [ExportTsInterface]
    public class TotalAmountClaimedReactModel
    {
        public bool HasEstimatedTaxes { get; set; }
        [TsNotNull, NotNull]
        public string TotalAmountClaimed { get; set; } = "";
    }
}