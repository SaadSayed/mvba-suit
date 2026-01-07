using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{

    public interface IHavePopulateCaseFeeFields : IAmValidatable
    {
        [NotNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
        string Amount { get; set; }
        [CanBeNull, ValidationType(typeof(SuitCaseFeeType))]
        string CaseFeeTypeKey { get; set; }
        [CanBeNull]
        string Description { get; set; }
        bool Paid { get; set; }
        [CanBeNull]
        string Payee { get; set; }
    }
}