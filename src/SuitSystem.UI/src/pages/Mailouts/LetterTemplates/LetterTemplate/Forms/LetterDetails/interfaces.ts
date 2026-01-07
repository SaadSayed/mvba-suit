import * as yup from 'yup';
import { letterValidationSchema } from './letterValidation';

export enum FormType {
    Edit = 'Edit',
    New = 'New'
}

export type ILetterDetailsFormData = yup.Asserts<typeof letterValidationSchema>;
export type ILetterDetailsFormNames = keyof ILetterDetailsFormData;