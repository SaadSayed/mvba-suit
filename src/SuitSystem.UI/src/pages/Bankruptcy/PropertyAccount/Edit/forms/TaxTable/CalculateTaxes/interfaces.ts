import * as yup from 'yup';
import { validationSchema } from './validation';
export type ICalculateTaxesFormData = yup.Asserts<typeof validationSchema>;
export type ICalculateTaxesFormNames = keyof ICalculateTaxesFormData;