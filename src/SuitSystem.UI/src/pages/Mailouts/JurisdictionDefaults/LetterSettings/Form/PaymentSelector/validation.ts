import * as yup from 'yup';

export const paymentSelectorValidation = {
    // Selection Flags
    SelectedPaymentInformation: yup.boolean().required(),
    SelectedElectronicPayment: yup.boolean().required(),
    SelectedPayInPerson: yup.boolean().required(),
    SelectedSpecialParagraph1: yup.boolean().required(),
    SelectedSpecialParagraph2: yup.boolean().required(),
    
    // Payment Information Fields
    PaymentInformation: yup.string(),
    ElectronicPayment: yup.string(),
    PayInPerson: yup.string(),
    SpecialParagraph1: yup.string(),
    SpecialParagraph2: yup.string(),
}