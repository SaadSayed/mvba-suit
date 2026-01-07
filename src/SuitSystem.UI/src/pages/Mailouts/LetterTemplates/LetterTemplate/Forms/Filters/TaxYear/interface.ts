import { OptionMustMustNotMay } from "../../../../../../../app/interfaces/options";
import * as yup from 'yup';
import { taxYearValidationSchema } from "./validation";
import { IListOption } from "../../../../../../../app/interfaces/IListOption";

export enum TaxYearType  {
    Between = 'between',
    For = 'forCurrentYear',
    All = 'all',
    Prior = 'priorToCurrentYear',
    PriorAndIncluding = 'priorToAndIncludingCurrentYear'
};

export type ITaxYearFormData = yup.Asserts<typeof taxYearValidationSchema>;
export type ITaxYearFormNames = keyof ITaxYearFormData;

// Jurisidiction Default Object 
export interface ITaxYearSelection {
    taxYearFilterType: IListOption; //  value is of type TaxYearType
    taxYearBegin: string;
    taxYearEnd: string;

    specificYearSelection: boolean;
    priorYearRequirement: IListOption;
    currentYearRequirement: IListOption;

    cannotHaveTaxesBefore: string;
    cannotHaveTaxesAfter: string;
    mostRecentTaxesAfter: string;
}