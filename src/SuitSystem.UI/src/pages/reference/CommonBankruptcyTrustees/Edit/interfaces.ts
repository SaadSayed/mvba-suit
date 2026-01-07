import {validation } from "./validation";
import * as yup from 'yup';

export type ICommonBankruptcyTrusteeFormData = yup.Asserts<typeof validation>
export type ICommonBankruptcyTruseteeFormNames = keyof ICommonBankruptcyTrusteeFormData;
