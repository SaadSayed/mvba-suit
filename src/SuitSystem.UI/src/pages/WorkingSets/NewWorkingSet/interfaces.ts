import * as yup from "yup";
import { validation } from "./validation";
export type IWorkingSetData = yup.Asserts<typeof validation>;
export type IWorkingSetsNames = keyof IWorkingSetData;