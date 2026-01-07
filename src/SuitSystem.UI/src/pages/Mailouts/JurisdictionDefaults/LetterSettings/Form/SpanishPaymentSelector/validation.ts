import * as yup from 'yup';

export const spanishPaymentSelectorValidation = { 
    // Selection Spanish Flags
    SelectedPaymentInformationSpanish: yup.boolean().required(),
    SelectedElectronicPaymentSpanish: yup.boolean().required(),
    SelectedPayInPersonSpanish: yup.boolean().required(),
    SelectedSpecialParagraph1Spanish: yup.boolean().required(),
    SelectedSpecialParagraph2Spanish: yup.boolean().required(),

    // Spanish Payment Information Fields
    PaymentInformationSpanish: yup.string(),
    ElectronicPaymentSpanish: yup.string(),
    PayInPersonSpanish: yup.string(),
    SpecialParagraph1Spanish: yup.string(),
    SpecialParagraph2Spanish: yup.string()
}