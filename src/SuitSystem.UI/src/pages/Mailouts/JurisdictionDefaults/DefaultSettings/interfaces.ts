import { IContactFormNames } from './Forms/Contact/interfaces';


import { IPaymentFormNames } from './Forms/Payment/interfaces';
import { jurisdictionDefaultValidationSchema } from './validation';
import * as yup from 'yup';

export enum FilterType {
    Contact = 'Contact',
    Address = 'Address',
    Payment = 'Payment',
    ProcessingDefaults = 'ProcessingDefaults',
    Holds = 'Holds',
    Instructions = 'Instructions'
}

export type IJurisdictionDefaultFormData = yup.Asserts<typeof jurisdictionDefaultValidationSchema>;

export interface IFormNames
    extends IContactFormNames,
        //  IAddressFormNames,
        IPaymentFormNames {
    Holds: string;
    SpecialInstructions: string;
}

// Jurisdiction Defaults Object

export interface IJurisdictionSpecialInstructions {
    letterName: string;
    payName: string;
    paymentInformation: string;
    electronictPayment: string;
    inPersonPayment: string;
    specialParagraph1: string;
    specialParagraph2: string;
}

