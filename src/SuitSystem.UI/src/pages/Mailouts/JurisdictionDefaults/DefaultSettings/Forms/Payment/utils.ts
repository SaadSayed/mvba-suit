import { JurisdictionDefaultModel } from "../../../../../../TypeScript/JurisdictionDefaultModel";
import { IPaymentInformation } from "./interfaces";

export function APIToPaymentInformation(api: JurisdictionDefaultModel): IPaymentInformation {
    return {
        letterName: api.LetterName ?? '',
        payName: api.PayName ?? '',
        paymentInformation: api.PaymentInformation ?? '',
        electronicPayment: api.ElectronicPayment ?? '',
        payInPerson: api.PayInPerson ?? '',
        specialParagraph1: api.SpecialParagraph1 ?? '',
        specialParagraph2: api.SpecialParagraph2 ?? '',
    }
}