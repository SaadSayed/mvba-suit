import * as yup from 'yup';
import { validationSchema } from './Edit/validation';

export interface IDebtorOtherBusinessNames {
    id: string;
    dBAs: string[];
    fDBAs: string[];
}

export type IDebtorOtherBusinessNamesFormData = yup.Asserts<typeof validationSchema>;
export type IDebtorOtherBusinessNamesFormNames = keyof IDebtorOtherBusinessNamesFormData;