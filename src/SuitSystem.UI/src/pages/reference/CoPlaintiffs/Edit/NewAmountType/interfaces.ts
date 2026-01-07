import { validation } from "./validation";
import * as yup from 'yup';

export type IAmountTypeFormData = yup.Asserts<typeof validation>
export type IAmountTypeFormNames = keyof IAmountTypeFormData;