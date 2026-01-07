import { JurisdictionLetterDefaultModel } from '../../../../../TypeScript/JurisdictionLetterDefaultModel';
import { APIToAddress } from '../../../../utilities/address/conversionUtils';
import { IJurisdictionLetter } from '../../../../../pages/Mailouts/JurisdictionDefaults/LetterSettings/interfaces';
import { AlertType } from '../../../../interfaces/AlertType';
import { Alert } from '../../../../../TypeScript/Alert';
import { alertToast } from '../../../configuration/alertToast';
import { validateAndAlert } from '../../workOrders/transforms/validateAndAlert';

export function APItoJurisdictionLetterDefault(
    jur: JurisdictionLetterDefaultModel | null
): IJurisdictionLetter  {
    validateAndAlert(jur ?? {}, "Jurisdiction Letter Default");
    
    if (!jur) {
        const alert = {
            Type: AlertType.Danger,
            Text: 'Jurisdiction letter default was found.'
        
        } as Alert;
        alertToast(alert);
        return {
            id: '',
            letterTemplateName: '',
            jurisdictionDefaultId: '',
            jurisdictionDefaultName: '',
            letterTemplateId: '',

            returnAddressList: [],
            letterheadAddressList: [],
            letterPhoneNumberList: [],

            selectedReturnAddress: '',
            selectedLetterheadAddress: '',
            selectedLetterPhoneNumber: '',

            letterName: '',
            paymentInformation: '',
            electronicPayment: '',
            inPersonPayment: '',
            specialParagraph1: '',
            specialParagraph2: '',

            usePaymentInformation: false,
            useElectronicPayment: false,
            usePayInPerson: false,
            useSpecialParagraph1: false,
            useSpecialParagraph2: false,

            // Spanish Versions
            paymentInformationSpanish: '',
            electronicPaymentSpanish: '',
            inPersonPaymentSpanish: '',
            specialParagraph1Spanish: '',
            specialParagraph2Spanish: '',

            usePayInPersonSpanish: false,
            usePaymentInformationSpanish: false,
            useElectronicPaymentSpanish: false,
            useSpecialParagraph1Spanish: false,
            useSpecialParagraph2Spanish: false,

            includeSpanishPayment: false,
    
            numberOfMonths: '3',
            minimumTaxAmount: '5'
        };
    }
    return {
        id: jur.Id,
        letterTemplateName: jur.LetterTemplateName,
        jurisdictionDefaultId: jur.JurisdictionDefaultId,
        jurisdictionDefaultName: '', // This is not in the API response
        letterTemplateId: jur.LetterTemplateId,

        // Used for the radio lists
        returnAddressList: jur.ReturnAddressList.map((address) => ({
            officeType: address.OfficeType,
            address: APIToAddress(address.Address)
        })),
        letterheadAddressList: jur.LetterheadAddressList.map((address) => ({
            officeType: address.OfficeType,
            address: APIToAddress(address.Address)
        })),
        letterPhoneNumberList: jur.LetterPhoneNumberList.map((phone) => ({
            phoneType: phone.PhoneType,
            phone: phone.Phone
        })),

        // Use for the selection for the radio lists
        selectedReturnAddress: jur.SelectedReturnAddress, // <-- OfficeType
        selectedLetterheadAddress: jur.SelectedLetterheadAddress, // <-- OfficeType
        selectedLetterPhoneNumber: jur.SelectedLetterPhoneNumber, // <-- PhoneType

        letterName: jur.LetterName,
        paymentInformation: jur.PaymentInformation,
        electronicPayment: jur.ElectronicPayment,
        inPersonPayment: jur.PayInPerson,
        specialParagraph1: jur.SpecialParagraph1,
        specialParagraph2: jur.SpecialParagraph2,

        usePaymentInformation: jur.UsePaymentInformation,
        useElectronicPayment: jur.UseElectronicPayment,
        usePayInPerson: jur.UsePayInPerson,
        useSpecialParagraph1: jur.UseSpecialParagraph1,
        useSpecialParagraph2: jur.UseSpecialParagraph2,
        numberOfMonths: jur.NumberOfMonths ?? '3',
        minimumTaxAmount: jur.MinimumTaxAmount ?? '5',

        // Spanish Versions
        paymentInformationSpanish: jur.PaymentInformationSpanish,
        electronicPaymentSpanish: jur.ElectronicPaymentSpanish,
        inPersonPaymentSpanish: jur.PayInPersonSpanish,
        specialParagraph1Spanish: jur.SpecialParagraph1Spanish,
        specialParagraph2Spanish: jur.SpecialParagraph2Spanish,

        usePayInPersonSpanish: jur.UsePayInPersonSpanish,
        usePaymentInformationSpanish: jur.UsePaymentInformationSpanish,
        useElectronicPaymentSpanish: jur.UseElectronicPaymentSpanish,
        useSpecialParagraph1Spanish: jur.UseSpecialParagraph1Spanish,
        useSpecialParagraph2Spanish: jur.UseSpecialParagraph2Spanish,

        includeSpanishPayment: jur.IncludeSpanish
    };
}
