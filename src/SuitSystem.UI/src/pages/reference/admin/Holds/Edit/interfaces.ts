import { validation } from "./validation";
import * as yup from 'yup';

export type IHoldEditForm = yup.Asserts<typeof validation>
export type IHoldFormNames = keyof IHoldEditForm;

