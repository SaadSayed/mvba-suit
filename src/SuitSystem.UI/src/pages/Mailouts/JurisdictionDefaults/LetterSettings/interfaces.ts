import { IAddress } from "../../../../app/interfaces/IAddress";
import { IPhone } from "../../../../app/interfaces/IPhone";

export interface IJurisdictionLetterListItem {
    id: string;
    letterTemplateName: string;
    jurisdictionDefaultId: string;
    jurisdictionDefaultName: string; // This is not in the API response
    letterTemplateId: string;
}

export interface IOfficeTypeAddress {
    officeType: string;
    address: IAddress;
}

export interface IOfficePhoneNumber {
    phoneType: string;
    phone: string;
}

export interface IJurisdictionLetterBase {
    returnAddressList: IOfficeTypeAddress[];
    letterheadAddressList: IOfficeTypeAddress[];
    letterPhoneNumberList: IOfficePhoneNumber[];

    selectedReturnAddress: string;
    selectedLetterheadAddress: string;
    selectedLetterPhoneNumber: string;

    letterName: string;
    paymentInformation: string;
    electronicPayment: string;
    inPersonPayment: string;
    specialParagraph1: string;
    specialParagraph2: string;

    // Spanish Payment Information
    paymentInformationSpanish: string;
    electronicPaymentSpanish: string;
    inPersonPaymentSpanish: string;
    specialParagraph1Spanish: string;
    specialParagraph2Spanish: string;

    usePaymentInformation: boolean;
    useElectronicPayment: boolean;
    usePayInPerson: boolean;
    useSpecialParagraph1: boolean;
    useSpecialParagraph2: boolean;

    // Spanish Payment Information Flags
    usePaymentInformationSpanish: boolean;
    useElectronicPaymentSpanish: boolean;
    usePayInPersonSpanish: boolean;
    useSpecialParagraph1Spanish: boolean;
    useSpecialParagraph2Spanish: boolean;

    includeSpanishPayment: boolean;

    numberOfMonths: string;
    minimumTaxAmount: string;
}

export interface IJurisdictionLetterSetup extends IJurisdictionLetterBase {
    letterTemplateName: string;
    jurisdictionDefaultId: string;
    letterTemplateId: string;
}

export interface IJurisdictionLetter extends IJurisdictionLetterListItem, IJurisdictionLetterBase {}