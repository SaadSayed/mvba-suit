import * as yup from 'yup';
import { searchPropertyAccountsValidationSchema } from './validation';
export type IBankruptcySearchPropertyAccountsFormData = yup.Asserts<typeof searchPropertyAccountsValidationSchema>;
export type IBankruptcySearchPropertyAccountsFormNames = keyof IBankruptcySearchPropertyAccountsFormData;