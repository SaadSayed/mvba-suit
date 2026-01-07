import * as yup from 'yup';
import { generateSampleLettersValidation } from './validation';

export type IGenerateSampleLettersFormData = yup.Asserts<typeof generateSampleLettersValidation>;
export type IGenerateSampleLettersFormNames = keyof IGenerateSampleLettersFormData;