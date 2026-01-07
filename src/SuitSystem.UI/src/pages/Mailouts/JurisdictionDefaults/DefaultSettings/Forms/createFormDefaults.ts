import { IJurisdictionDefault } from "../../interfaces";
import { IJurisdictionDefaultFormData } from "../interfaces";

export function getFormDefaults(jurisdictionItem: IJurisdictionDefault): IJurisdictionDefaultFormData {
    return {
        ContactName: jurisdictionItem.contactName ?? '',
        ContactType: jurisdictionItem.contactType ?? '',
        ContactFax: jurisdictionItem.fax ?? '',
        ContactPhone: jurisdictionItem.phone ?? '',
        Email: jurisdictionItem.email ?? '',
        LetterName: jurisdictionItem.letterName ?? '',
        PayName: jurisdictionItem.payName ?? '',
        PaymentInformation: jurisdictionItem.paymentInformation ?? '',
        ElectronicPayment: jurisdictionItem.electronicPayment ?? '',
        PayInPerson: jurisdictionItem.payInPerson ?? '',
        SpecialParagraph1: jurisdictionItem.specialParagraph1 ?? '',
        SpecialParagraph2: jurisdictionItem.specialParagraph2 ?? '',
        Holds: jurisdictionItem.holds ?? [],
        SpecialInstructions:  jurisdictionItem.specialInstructions ?? '',
        // Spanish Versions
        LetterNameSpanish: jurisdictionItem.letterNameSpanish ?? '',
        PaymentInformationSpanish: jurisdictionItem.paymentInformationSpanish ?? '',
        ElectronicPaymentSpanish: jurisdictionItem.electronicPaymentSpanish ?? '',
        PayInPersonSpanish: jurisdictionItem.payInPersonSpanish ?? '',
        SpecialParagraph1Spanish: jurisdictionItem.specialParagraph1Spanish ?? '',
        SpecialParagraph2Spanish: jurisdictionItem.specialParagraph2Spanish ?? '',
    }
}