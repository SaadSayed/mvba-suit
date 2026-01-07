import * as yup from 'yup';
import { validationSchema } from './validation';
export type IEstimateTaxes = yup.Asserts<typeof validationSchema>;
export type IEstimateTaxesFormNames = keyof IEstimateTaxes;