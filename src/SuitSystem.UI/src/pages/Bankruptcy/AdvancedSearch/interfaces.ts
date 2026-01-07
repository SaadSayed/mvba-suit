
import * as yup from 'yup';
import { advancedSearchValidationSchema } from './validation';

export type IBankruptcyAdvancedSearchFormData = yup.Asserts<typeof advancedSearchValidationSchema>;
export type IBankruptcyAdvancedSearchFormNames = keyof IBankruptcyAdvancedSearchFormData;