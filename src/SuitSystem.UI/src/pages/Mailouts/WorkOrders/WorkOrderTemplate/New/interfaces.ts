import { setupFormValidation } from "./validation";
import * as yup from "yup";

export type ISetupFormData = yup.InferType<typeof setupFormValidation>