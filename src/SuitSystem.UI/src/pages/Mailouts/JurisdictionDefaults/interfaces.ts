import { IFormComment } from "../../../app/interfaces/IFormComment";
import { IListOption, IListOptionWithSelection } from "../../../app/interfaces/IListOption";
import { IPhone } from "../../../app/interfaces/IPhone";
import { IRadioListOption } from "../../../app/interfaces/IRadioListOption";

export interface IJurisdictionDefaultListItem {
    id: string;
    jurisdictionName: string;
   // jurisdictionCode: string;
  //  inactive: boolean;
   // displayOrderNumber: number;
}

export interface IJurisdictionDefault extends IJurisdictionDefaultListItem {
    // contact information
    contactType: string;
    contactName: string;
    phone: string;
    fax: string;
    email: string;
    // Payment Information 
   // returnAddressList: IRadioListOption[];
   // letterheadAddressList: IRadioListOption[];
   // letterPhoneNumberList : IRadioListOption[]
    letterName: string;
    payName: string;
    paymentInformation: string;
    electronicPayment: string; // CrediCardStatement
    payInPerson: string;
    specialParagraph1: string;
    specialParagraph2: string;
    holds: string[];
    specialInstructions: string; // IFormComment[];

    // Spanish Versions 
    letterNameSpanish: string;
    paymentInformationSpanish: string;
    electronicPaymentSpanish: string;
    payInPersonSpanish: string;
    specialParagraph1Spanish: string;
    specialParagraph2Spanish: string;
   
}