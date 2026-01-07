import { Request as UpdateRequest } from "../../../../../TypeScript/JurisdictionLetterDefaultsController.Update.request";
import { IJurisdictionLetterFormData } from '../../../../../pages/Mailouts/JurisdictionDefaults/LetterSettings/Form/interfaces';

export function formToAPIUpdateRequest(id: string, data: IJurisdictionLetterFormData): UpdateRequest {
    return {
        Id: id,
        SelectedReturnAddress: data.ReturnAddress,
        SelectedLetterheadAddress: data.LetterheadAddress,
        SelectedLetterPhoneNumber: data.LetterPhoneNumber,

        // Payment Information Flags
        UsePaymentInformation: data.SelectedPaymentInformation,
        UseElectronicPayment: data.SelectedElectronicPayment,
        UsePayInPerson: data.SelectedPayInPerson,
        UseSpecialParagraph1: data.SelectedSpecialParagraph1,
        UseSpecialParagraph2: data.SelectedSpecialParagraph2,

        // Spanish Payment Information Flags
        UsePaymentInformationSpanish: data.SelectedPaymentInformationSpanish,
        UseElectronicPaymentSpanish: data.SelectedElectronicPaymentSpanish,
        UsePayInPersonSpanish: data.SelectedPayInPersonSpanish,
        UseSpecialParagraph1Spanish: data.SelectedSpecialParagraph1Spanish,
        UseSpecialParagraph2Spanish: data.SelectedSpecialParagraph2Spanish,

        NumberOfMonths: data.NumberOfMonths ?? '1',
        MinimumTaxAmount: data.MinimumAmount
    }
}