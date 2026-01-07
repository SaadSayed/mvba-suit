using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class PenaltyAndInterestRateReactModel
    {
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string Name { get; set; } = "";
        public bool CalculateFees { get; set; }
        [TsNotNull, NotNull]
        public string EffectiveTaxYear { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel InterestCalcType { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string NewInterestMonthlyRate { get; set; } = "";
        [TsNotNull, NotNull]
        public string OldInterestMonthlyRate { get; set; } = "";
        [TsNotNull, NotNull]
        public string PenaltyMaxRate { get; set; } = "";
        [TsNotNull, NotNull]
        public string PenaltyMonthlyRate { get; set; } = "";
        [TsNotNull, NotNull]
        public string PenaltyRateOffset { get; set; } = "";
    }
}