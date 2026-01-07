import * as yup from 'yup';
import { accountsAndTaxRecordsValidationSchema } from "./validation";
import { IListOption } from "../../../../../../../app/interfaces/IListOption";

export type IAccountsAndTaxRecordsFormData = yup.Asserts<typeof accountsAndTaxRecordsValidationSchema>;
export type IAccountsAndTaxRecordsFormNames = keyof IAccountsAndTaxRecordsFormData;

export interface IAccountsAndTaxRecords {
    halfPayType: IListOption; // OptionAccountsOrTaxRecords;
    halfPayInclude: IListOption; // OptionIncludeExcludeOnly;
    quarterPayType: IListOption; // OptionAccountsOrTaxRecords;
    quarterPayInclude: IListOption; // OptionIncludeExcludeOnly;
    nonDeliquentTaxRecords: string[]; //boolean;
    notSubjectToAttorneyFees: string[]; // boolean;
}