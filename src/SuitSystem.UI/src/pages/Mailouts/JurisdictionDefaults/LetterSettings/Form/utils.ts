import { isNullOrUndefined } from "util";
import { IJurisdictionLetter, IJurisdictionLetterSetup } from "../interfaces";
import { IJurisdictionLetterFormData } from "./interfaces";

export function getDefaults(jur: IJurisdictionLetter | IJurisdictionLetterSetup): IJurisdictionLetterFormData {
   
    return {
        ReturnAddress: jur.hasOwnProperty('id') ? jur.selectedReturnAddress :  '',
        LetterheadAddress: jur.hasOwnProperty('id')? jur.selectedLetterheadAddress : '', 
        LetterPhoneNumber: jur.hasOwnProperty('id') ? jur.selectedLetterPhoneNumber : '',

        SelectedPaymentInformation: jur.usePaymentInformation,
        SelectedElectronicPayment: jur.useElectronicPayment,
        SelectedPayInPerson: jur.usePayInPerson ?? false,
        SelectedSpecialParagraph1: jur.useSpecialParagraph1,
        SelectedSpecialParagraph2: jur.useSpecialParagraph2,

        SelectedPaymentInformationSpanish: jur.usePaymentInformationSpanish ?? false,
        SelectedElectronicPaymentSpanish: jur.useElectronicPaymentSpanish ?? false,
        SelectedPayInPersonSpanish: jur.usePayInPersonSpanish ?? false,
        SelectedSpecialParagraph1Spanish: jur.useSpecialParagraph1Spanish ?? false,
        SelectedSpecialParagraph2Spanish: jur.useSpecialParagraph2Spanish ?? false,

        NumberOfMonths: jur.numberOfMonths ?? null,
        MinimumAmount: jur.minimumTaxAmount,

        PaymentInformation: jur.paymentInformation,
        ElectronicPayment: jur.electronicPayment,
        PayInPerson: jur.inPersonPayment ?? '',
        SpecialParagraph1: jur.specialParagraph1,
        SpecialParagraph2: jur.specialParagraph2, 

        PaymentInformationSpanish: jur.paymentInformationSpanish ?? '',
        ElectronicPaymentSpanish: jur.electronicPaymentSpanish ?? '',
        PayInPersonSpanish: jur.inPersonPaymentSpanish ?? '',
        SpecialParagraph1Spanish: jur.specialParagraph1Spanish ?? '',
        SpecialParagraph2Spanish: jur.specialParagraph2Spanish ?? ''
    }
}

export const FORM_DEFAULTS: IJurisdictionLetterFormData = {
    ReturnAddress: '',
    LetterheadAddress: '',
    LetterPhoneNumber: '',

    SelectedPaymentInformation: false,
    SelectedElectronicPayment: false,
    SelectedPayInPerson: false,
    SelectedSpecialParagraph1: false,
    SelectedSpecialParagraph2: false,

    SelectedPaymentInformationSpanish: false,
    SelectedElectronicPaymentSpanish: false,
    SelectedPayInPersonSpanish: false,
    SelectedSpecialParagraph1Spanish: false,
    SelectedSpecialParagraph2Spanish: false,
    
    PaymentInformation: '',
    ElectronicPayment: '',
    PayInPerson: '',
    SpecialParagraph1: '',
    SpecialParagraph2: '',

    PaymentInformationSpanish: '',
    ElectronicPaymentSpanish: '',
    PayInPersonSpanish: '',
    SpecialParagraph1Spanish: '',
    SpecialParagraph2Spanish: '',

    NumberOfMonths: '',
    MinimumAmount: ''
}