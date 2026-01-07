import { filterValidation } from "./validation";
import * as yup from 'yup';

export type IFilterData = yup.Asserts<typeof filterValidation>;
export type IFilterNames = keyof IFilterData;