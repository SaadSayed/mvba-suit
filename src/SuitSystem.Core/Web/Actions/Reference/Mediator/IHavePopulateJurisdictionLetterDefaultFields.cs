using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    public interface IHavePopulateJurisdictionLetterDefaultFields : IAmValidatable
    {
        // selections must match the values in the radio list options

        [CanBeNull, ValidationType(typeof(LetterAddressType))]
        string SelectedReturnAddress { get; } // Type Key 
        [CanBeNull, ValidationType(typeof(LetterAddressType))]
        string SelectedLetterheadAddress { get; }
        [CanBeNull, ValidationType(typeof(LetterPhoneNumberType))]
        string SelectedLetterPhoneNumber { get; }

        // Selected text fields
        bool UsePaymentInformation { get; }
        bool UseElectronicPayment { get; }
        bool UsePayInPerson { get; }
        bool UseSpecialParagraph1 { get; }
        bool UseSpecialParagraph2 { get; }
        bool UsePaymentInformationSpanish { get; }
        bool UseElectronicPaymentSpanish { get; }
        bool UsePayInPersonSpanish { get; }
        bool UseSpecialParagraph1Spanish { get; }
        bool UseSpecialParagraph2Spanish { get; }

        // Processing Defaults
        [CanBeNull, ValidationType(FieldValidationType.Digits)]
        string NumberOfMonths { get; }
        [CanBeNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
        string MinimumTaxAmount { get; }
    }
}