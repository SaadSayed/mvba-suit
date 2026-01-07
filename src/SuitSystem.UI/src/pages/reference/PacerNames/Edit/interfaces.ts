import { pacerValidation } from "./validation";
import * as yup from 'yup';

export type IPacerFormData = yup.Asserts<typeof pacerValidation>;
export type IPacerFormNames = keyof IPacerFormData;