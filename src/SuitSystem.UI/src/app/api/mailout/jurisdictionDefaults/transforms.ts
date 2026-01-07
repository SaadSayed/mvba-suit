import { JurisdictionDefaultListItem } from "../../../../TypeScript/JurisdictionDefaultListItem";
import { JurisdictionDefaultModel } from "../../../../TypeScript/JurisdictionDefaultModel";
import { IJurisdictionDefault, IJurisdictionDefaultListItem } from "../../../../pages/Mailouts/JurisdictionDefaults/interfaces";
import { Request } from "../../../../TypeScript/JurisdictionDefaultsController.Update.request";
import { IJurisdictionDefaultFormData } from "../../../../pages/Mailouts/JurisdictionDefaults/DefaultSettings/interfaces";
import { AlertType } from "../../../interfaces/AlertType";
import { Alert } from "../../../../TypeScript/Alert";
import { alertToast } from "../../configuration/alertToast";
import { validateAndAlert } from "../workOrders/transforms/validateAndAlert";

export function APIToJurisdictionDefault(api: JurisdictionDefaultModel | null): IJurisdictionDefault {
    validateAndAlert(api ?? {}, "Jurisdiction Default");
    
    if (!api) {
        const alert = {
            Type: AlertType.Danger,
            Text: 'No jurisdiction default was found.'
        
        } as Alert;
        alertToast(alert);
        return {
            id: '',
            jurisdictionName: '',
            contactName: '',
            contactType: '',
            phone:   '',
            fax:   '',
            email: '',
            letterName: '',
            payName: '',
            paymentInformation: '',
            electronicPayment: '',
            payInPerson: '',
            specialParagraph1: '',
            specialParagraph2: '',
            holds: [],
            specialInstructions: '',
            // Spanish Versions
            letterNameSpanish: '',
            paymentInformationSpanish: '',
            electronicPaymentSpanish: '',
            payInPersonSpanish: '',
            specialParagraph1Spanish: '',
            specialParagraph2Spanish: '',
        };
    }
    return {
        id: api.Id,
        jurisdictionName: api.JurisdictionName,
        contactName: api.ContactName,
        contactType: api.ContactType,
        phone: api.ContactPhone,
        fax: api.ContactFax,
        email: api.ContactEmail,
        letterName: api.LetterName,
        payName: api.PayName,
        paymentInformation: api.PaymentInformation,
        electronicPayment: api.ElectronicPayment,
        payInPerson: api.PayInPerson,
        specialParagraph1: api.SpecialParagraph1,
        specialParagraph2: api.SpecialParagraph2,
        holds: api.Holds ?? [],
        specialInstructions: api.SpecialInstructions,
        
        // Spanish Versions
        letterNameSpanish: api.LetterNameSpanish,
        paymentInformationSpanish: api.PaymentInformationSpanish,
        electronicPaymentSpanish: api.ElectronicPaymentSpanish,
        payInPersonSpanish: api.PayInPersonSpanish,
        specialParagraph1Spanish: api.SpecialParagraph1Spanish,
        specialParagraph2Spanish: api.SpecialParagraph2Spanish,
    }
}

// JurisdictionListItemModel
export function APIToJurisdictionDefaultsList(jurisdictionDefaultsList: JurisdictionDefaultListItem): IJurisdictionDefaultListItem {
    return {
        id: jurisdictionDefaultsList.Id,
        jurisdictionName: jurisdictionDefaultsList.JurisdictionName ?? '',
    };
}

export function formDataToAPIRequest(id: string, data: IJurisdictionDefaultFormData): Request {
    return {
        Id: id,
        ContactType: data.ContactType ?? '',
        ContactName: data.ContactName,
        ContactPhone: data.ContactPhone ?? '',
        ContactFax: data.ContactFax ?? '',
        ContactEmail: data.Email ?? '',
        LetterName: data.LetterName ?? '',
        PayName: data.PayName ?? '',
        PaymentInformation: data.PaymentInformation ?? '',
        ElectronicPayment: data.ElectronicPayment ?? '',
        PayInPerson: data.PayInPerson ?? '',
        SpecialParagraph1: data.SpecialParagraph1 ?? '',
        SpecialParagraph2: data.SpecialParagraph2 ?? '',
        Holds: data.Holds ?? [],
        SpecialInstructions: data.SpecialInstructions ?? '',

        // Spanish Versions
        LetterNameSpanish: data.LetterNameSpanish ?? '',
        PaymentInformationSpanish: data.PaymentInformationSpanish ?? '',
        ElectronicPaymentSpanish: data.ElectronicPaymentSpanish ?? '',
        PayInPersonSpanish: data.PayInPersonSpanish ?? '',
        SpecialParagraph1Spanish: data.SpecialParagraph1Spanish ?? '',
        SpecialParagraph2Spanish: data.SpecialParagraph2Spanish ?? '',
    };
}