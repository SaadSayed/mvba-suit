using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{

    public interface IHavePopulatePenaltyAndInterestRateFields : IAmValidatable
    {
        [NotNull, ValidationType(FieldValidationType.Year)]
        string EffectiveTaxYear { get; }
        [NotNull, ValidationType(FieldValidationType.NonNegativeRate)]
        string PenaltyMaxRate { get; }
        [NotNull, ValidationType(FieldValidationType.NonNegativeRate)]
        string PenaltyMonthlyRate { get; }
        [NotNull, ValidationType(FieldValidationType.NonNegativeRate)]
        string PenaltyRateOffset { get; }
        [NotNull, ValidationType(FieldValidationType.NonNegativeRate)]
        string OldInterestMonthlyRate { get; }
        [NotNull, ValidationType(FieldValidationType.NonNegativeRate)]
        string NewInterestMonthlyRate { get; }
        [NotNull, ValidationType(typeof(InterestCalcType))]
        string InterestCalcTypeKey { get; }
        bool CalculateFees { get; }
    }
}