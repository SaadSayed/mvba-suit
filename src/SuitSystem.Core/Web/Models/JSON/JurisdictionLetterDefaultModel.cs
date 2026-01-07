using System.Collections.Generic;

using JetBrains.Annotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class JurisdictionLetterDefaultModel : JurisdictionLetterDefaultListItem
    {
        // selections must match the values in the radio list options
        public IList<ReactOfficeAddress> ReturnAddressList { get; set; }
        public IList<ReactOfficeAddress> LetterheadAddressList { get; set; }
        public IList<StringPhoneWithType> LetterPhoneNumberList { get; set; }
        public string SelectedReturnAddress { get; set; } // Type Key 
        public string SelectedLetterheadAddress { get; set; }
        public string SelectedLetterPhoneNumber { get; set; }

        // Payment Information (pointer to Jurisdiction Default)
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string LetterName { get; set; } = null;
        [CanBeNull]
        public string PaymentInformation { get; set; }
        [CanBeNull]
        public string ElectronicPayment { get; set; } // CreditCardStatement
        [CanBeNull]
        public string PayInPerson { get; set; }
        [CanBeNull]
        public string SpecialParagraph1 { get; set; }
        [CanBeNull]
        public string SpecialParagraph2 { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string LetterNameSpanish { get; set; } = null;
        [CanBeNull]
        public string PaymentInformationSpanish { get; set; }
        [CanBeNull]
        public string ElectronicPaymentSpanish { get; set; } // CreditCardStatement
        [CanBeNull]
        public string PayInPersonSpanish { get; set; }
        [CanBeNull]
        public string SpecialParagraph1Spanish { get; set; }
        [CanBeNull]
        public string SpecialParagraph2Spanish { get; set; }

        // Selected text fields
        public bool UsePaymentInformation { get; set; }
        public bool UseElectronicPayment { get; set; }
        public bool UsePayInPerson { get; set; }
        public bool UseSpecialParagraph1 { get; set; }
        public bool UseSpecialParagraph2 { get; set; }
        public bool UsePaymentInformationSpanish { get; set; }
        public bool UseElectronicPaymentSpanish { get; set; }
        public bool UsePayInPersonSpanish { get; set; }
        public bool UseSpecialParagraph1Spanish { get; set; }
        public bool UseSpecialParagraph2Spanish { get; set; }

        // Processing Defaults
        public string NumberOfMonths { get; set; }
        public string MinimumTaxAmount { get; set; }
        public bool IncludeSpanish { get; set; }
    }
}