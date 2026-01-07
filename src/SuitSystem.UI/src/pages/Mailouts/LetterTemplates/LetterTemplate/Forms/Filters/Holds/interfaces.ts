import { holdsValidationSchema } from "./validation";
import * as yup from 'yup';

export type IHoldsFormData = yup.Asserts<typeof holdsValidationSchema>;
export type IHoldsFormNames = keyof IHoldsFormData;

export interface IHolds {
    holds: string[];
}