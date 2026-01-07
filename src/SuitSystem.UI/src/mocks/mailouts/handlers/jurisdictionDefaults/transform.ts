import { JurisdictionDefaultListItem } from "../../../../TypeScript/JurisdictionDefaultListItem";
import { JurisdictionDefaultModel } from "../../../../TypeScript/JurisdictionDefaultModel";
import { Request } from '../../../../TypeScript/JurisdictionDefaultsController.Update.request';

export function tranformRequestToResponse(request: Request): JurisdictionDefaultModel {
    return {
        Id: request.Id,
        JurisdictionName: 'Anderson' ,
        ContactType: request.ContactType ?? '',
        ContactName: request.ContactName ?? '',
        ContactPhone: request.ContactPhone ?? '',
        ContactFax: request.ContactFax ?? '',
        ContactEmail: request.ContactEmail ?? '',
        LetterName: request.LetterName ?? '',
        PayName: request.PayName ?? '',
        PaymentInformation: request.PaymentInformation ?? '',
        ElectronicPayment: request.ElectronicPayment ?? '',
        PayInPerson: request.PayInPerson ?? '',
        SpecialParagraph1: request.SpecialParagraph1 ?? '',
        SpecialParagraph2: request.SpecialParagraph2 ?? '',   
        Holds: request.Holds,
        SpecialInstructions: request.SpecialInstructions ?? '',
        // MiniumTaxAmount is part of the jurisdiction. However, it is not an editable field.
        MinimumTaxAmount: '5.00', // <-- Mock example value

        // Spanish Versions
        LetterNameSpanish: request.LetterNameSpanish ?? '',
        PaymentInformationSpanish: request.PaymentInformationSpanish ?? '',
        ElectronicPaymentSpanish: request.ElectronicPaymentSpanish ?? '',
        PayInPersonSpanish: request.PayInPersonSpanish ?? '',
        SpecialParagraph1Spanish: request.SpecialParagraph1Spanish ?? '',
        SpecialParagraph2Spanish: request.SpecialParagraph2Spanish ?? '',
    }
}