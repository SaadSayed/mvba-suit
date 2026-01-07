using System.Collections.Generic;

using SuitSystem.Core.Web.Actions.Reference.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class JurisdictionLetterDefaultInitialModel : IHavePopulateJurisdictionLetterDefaultFields
    {
        public string JurisdictionDefaultId { get; set; }

        // selections must match the values in the radio list options
        public IList<ReactOfficeAddress> ReturnAddressList { get; set; }
        public IList<ReactOfficeAddress> LetterheadAddressList { get; set; }
        public IList<StringPhoneWithType> LetterPhoneNumberList { get; set; }

        [TsNull]
        public string SelectedReturnAddress { get; set; } // Type Key 
        [TsNull]
        public string SelectedLetterheadAddress { get; set; }
        [TsNull]
        public string SelectedLetterPhoneNumber { get; set; }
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

        // Payment Information (pointer to Jurisdiction Default)
        public string LetterName { get; set; }
        public string PaymentInformation { get; set; }
        public string ElectronicPayment { get; set; } // CreditCardStatement
        public string PayInPerson { get; set; }
        public string SpecialParagraph1 { get; set; }
        public string SpecialParagraph2 { get; set; }

        // Processing Defaults
        [TsNull]
        public string NumberOfMonths { get; set; }
        [TsNull]
        public string MinimumTaxAmount { get; set; }
    }
}