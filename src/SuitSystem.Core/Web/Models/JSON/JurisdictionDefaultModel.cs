using System.Collections.Generic;

using SuitSystem.Core.Web.Actions.Reference;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface, TsIgnoreBase]
    public class JurisdictionDefaultModel : IHaveSharedJurisdictionDefaultFields, IHaveMinimumTaxAmount
    {
        // contact information
        public string Id { get; set; }
        public string JurisdictionName { get; set; }
        public string ContactType { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactFax { get; set; }
        public string ContactEmail { get; set; }
    
        // Payment Information 
        public string LetterName { get; set; } // this is not Letter Template name
        public string PayName { get; set; }
        public string PaymentInformation { get; set; }
        public string ElectronicPayment { get; set; } // CreditCardStatement
        public string PayInPerson { get; set; }
        public string SpecialParagraph1 { get; set; }
        public string SpecialParagraph2 { get; set; }

        // Payment Information - Spanish
        public string LetterNameSpanish { get; set; } // this is not Letter Template name
        public string PaymentInformationSpanish { get; set; }
        public string ElectronicPaymentSpanish { get; set; } // CreditCardStatement
        public string PayInPersonSpanish { get; set; }
        public string SpecialParagraph1Spanish { get; set; }
        public string SpecialParagraph2Spanish { get; set; }


        public string MinimumTaxAmount { get; set; }

        // Holds  
        public IList<string> Holds { get; set; } = new List<string>();

        // special instructions
        public string SpecialInstructions { get; set; }
    }
}