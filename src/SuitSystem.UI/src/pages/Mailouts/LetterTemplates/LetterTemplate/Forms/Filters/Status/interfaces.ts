import * as yup from 'yup';
import { statusValidationSchema } from "./validation";
import { IListOption } from "../../../../../../../app/interfaces/IListOption";

export interface IBankruptcyAndSuitStatus {
    includeBankruptcyAccounts: string[];
    activeSuits: IListOption; // OptionIncludeExcludeOnly
    judgments: IListOption; // OptionIncludeExcludeOnly
}


export type IBankruptcyAndSuitStatusFormData = yup.Asserts<typeof statusValidationSchema>;
export type IBankruptcyAndSuitStatusFormNames = keyof IBankruptcyAndSuitStatusFormData;