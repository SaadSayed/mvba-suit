
export interface IPaymentFormNames {
    LetterName: string;
    PayName: string;
    PaymentInformation: string;
    ElectronicPayment: string;
    PayInPerson: string;
    SpecialParagraph1: string;
    SpecialParagraph2: string;

    // spanish Versions
   LetterNameSpanish: string;
   PaymentInformationSpanish: string;
   ElectronicPaymentSpanish: string;
   PayInPersonSpanish: string;
   SpecialParagraph1Spanish: string;
   SpecialParagraph2Spanish: string;
}

export interface IPaymentFormDataJurisidictionLetter {
    PaymentInformation: string;
    ElectronicPayment: string;
    PayInPerson: string;
    SpecialParagraph1: string;
    SpecialParagraph2: string;

   // spanish Versions
   LetterNameSpanish: string;
   PaymentInformationSpanish: string;
   ElectronicPaymentSpanish: string;
   PayInPersonSpanish: string;
   SpecialParagraph1Spanish: string;
   SpecialParagraph2Spanish: string;
}
export interface IPaymentFormData extends IPaymentFormDataJurisidictionLetter{
    LetterName: string;
    PayName: string;
}

export interface IPaymentInformation {
    letterName: string;
    payName: string;
    paymentInformation: string;
    electronicPayment: string;
    payInPerson: string;
    specialParagraph1: string;
    specialParagraph2: string;
}