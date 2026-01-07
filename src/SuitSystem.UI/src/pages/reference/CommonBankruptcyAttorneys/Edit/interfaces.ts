import {validation } from "./validation";
import * as yup from 'yup';

export type ICommonBankruptcyAttorneyFormData = yup.Asserts<typeof validation>
export type ICommonBankruptcyAttorneyFormNames = keyof ICommonBankruptcyAttorneyFormData;
