import { ILetterTemplateListItem } from '../List/interfaces';
import { IAccountsAndTaxRecords } from './Forms/Filters/AccountsAndTaxRecords/interfaces';
import { IHolds } from './Forms/Filters/Holds/interfaces';
import { IPropertyTypeYearSelection } from './Forms/Filters/PropertyTypeYearSelection/interfaces';
import { IPropertyTypes } from './Forms/Filters/PropertyTypes/interface';
import { IBankruptcyAndSuitStatus } from './Forms/Filters/Status/interfaces';
import { ITaxYearSelection } from './Forms/Filters/TaxYear/interface';
import { validation } from './validation';
import * as yup from 'yup';

export interface ILetterTemplate
    extends ILetterTemplateListItem,
        ITaxYearSelection,
        IBankruptcyAndSuitStatus,
        IPropertyTypeYearSelection,
        IPropertyTypes,
        IAccountsAndTaxRecords,
        IHolds {
    description: string;
    letterCode: string;
    maxAccounts: string;
    taxCodeYear: string;
    taxCodeDate: Date | null;
    deadlineDate: Date | null;
    calculateDeadlineDate: boolean;
    includeSpanish: boolean;
}

export type ILetterTemplateFormData = yup.Asserts<typeof validation>;
export type ILetterTemplateFormNames = keyof ILetterTemplateFormData;

export interface ILetterTemplateData extends ILetterTemplateFormData {
    Name: string;
    Description: string;
    LetterCode: string;
    MaxAccounts: string;
}
