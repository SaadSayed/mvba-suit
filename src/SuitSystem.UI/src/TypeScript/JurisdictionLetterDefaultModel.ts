/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { JurisdictionLetterDefaultListItem } from "./JurisdictionLetterDefaultListItem";
import { ReactOfficeAddress } from "./ReactOfficeAddress";
import { StringPhoneWithType } from "./StringPhoneWithType";

export interface JurisdictionLetterDefaultModel extends JurisdictionLetterDefaultListItem {
    ReturnAddressList: ReactOfficeAddress[];
    LetterheadAddressList: ReactOfficeAddress[];
    LetterPhoneNumberList: StringPhoneWithType[];
    SelectedReturnAddress: string;
    SelectedLetterheadAddress: string;
    SelectedLetterPhoneNumber: string;
    LetterName: string;
    PaymentInformation: string;
    ElectronicPayment: string;
    PayInPerson: string;
    SpecialParagraph1: string;
    SpecialParagraph2: string;
    LetterNameSpanish: string;
    PaymentInformationSpanish: string;
    ElectronicPaymentSpanish: string;
    PayInPersonSpanish: string;
    SpecialParagraph1Spanish: string;
    SpecialParagraph2Spanish: string;
    UsePaymentInformation: boolean;
    UseElectronicPayment: boolean;
    UsePayInPerson: boolean;
    UseSpecialParagraph1: boolean;
    UseSpecialParagraph2: boolean;
    UsePaymentInformationSpanish: boolean;
    UseElectronicPaymentSpanish: boolean;
    UsePayInPersonSpanish: boolean;
    UseSpecialParagraph1Spanish: boolean;
    UseSpecialParagraph2Spanish: boolean;
    NumberOfMonths: string;
    MinimumTaxAmount: string;
    IncludeSpanish: boolean;
}
