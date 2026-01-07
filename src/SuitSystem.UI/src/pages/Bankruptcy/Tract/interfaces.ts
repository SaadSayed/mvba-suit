import { IAddress } from "../../../app/interfaces/IAddress";
import * as yup from 'yup';
import { bankruptcyTractValidationSchema } from "./Edit/validation";
import { IListOption } from "../../../app/interfaces/IListOption";

export interface IBankruptcyBaseTract {
    id: string;
    bankruptcyCaseId: string;
    accountNumber: string;
    assessedName: string;
    propertyDescription: string;
}

export interface IBankruptcyTract extends IBankruptcyBaseTract {
    jurisdictions: IListOption[];
    propertyDescription: string;
    situsAddress: IAddress;
    isActive: boolean;
    displayOrderNumber: string;
    propertyType: IListOption;
    propertyAccounts: string[]; // ids
    bankruptcyClaims: string[]; // ids
    baseTax: string;
    totalTax: string;
    dateOfLastClaim: Date | null;
    yearsDue: string;
    hasClaims: boolean;
}

export type IBankruptcyTractFormData = yup.Asserts<typeof bankruptcyTractValidationSchema>;
export type IBankruptcyTractFormNames = keyof IBankruptcyTractFormData;