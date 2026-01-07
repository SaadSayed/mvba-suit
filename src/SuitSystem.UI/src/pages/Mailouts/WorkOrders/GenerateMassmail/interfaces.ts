import { validationSchema } from "./validation";
import * as yup from 'yup';

export type IGenerateMassmailFormData = yup.Asserts<typeof validationSchema>;
export type IGenerateMassmaillFormNames = keyof IGenerateMassmailFormData;