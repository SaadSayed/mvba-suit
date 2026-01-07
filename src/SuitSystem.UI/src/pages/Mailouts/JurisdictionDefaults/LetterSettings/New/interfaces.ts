import { setupFormValidation } from "./validation";
import * as yup from "yup";

export type ISetupFormData = yup.Asserts<typeof setupFormValidation>;
export type ISetupFormNames = keyof ISetupFormData;