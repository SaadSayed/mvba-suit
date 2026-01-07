import { IListOption } from "../../../app/interfaces/IListOption";
import * as yup from 'yup';
import { validationSchema } from "./Edit/form/validation";
import { createCaseValidationSchema } from "./New/validation";

export interface ICaseAlert {
    message: string;
    messageType: string;
}

export interface ICaseTotalClaimed {
    hasEstimatedTaxes: boolean;
    totalAmountClaimed: string;
}

export interface IBankruptcyCase {
    id: string;
    courtState: IListOption;
    courtDistrict: string;
    courtDivision: string;
    assetType: IListOption;
    chapterType: IListOption;
    status: IListOption;
    signingAttorney: IListOption;
    caseNumber: string;
    chapterConversionDate: null | Date;
    dateFiled: null | Date;
    statusDate: null | Date;
    caseAlert: string;
    judge: string;
    suitsLastChecked: ICaseAlert;
    taxesLastChecked: ICaseAlert;
    totalAmountClaimed: ICaseTotalClaimed;
}

export type IBankruptcyCaseFormData = yup.Asserts<typeof validationSchema>;
export type IBankruptcyCaseFormNames = keyof IBankruptcyCaseFormData; 

export type IBankruptcyCreateCaseFormData = yup.Asserts<typeof createCaseValidationSchema>;
export type IBankruptcyCreateCaseFormNames = keyof IBankruptcyCreateCaseFormData;