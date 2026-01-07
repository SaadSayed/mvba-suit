import { newValidationSchema } from "./validation";
import * as yup from 'yup';

export type IClerkFormData = yup.Asserts<typeof newValidationSchema>
export type IClerkFormNames = keyof IClerkFormData;
