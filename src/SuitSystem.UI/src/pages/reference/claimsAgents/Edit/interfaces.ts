import { validation } from "./validation";
import * as yup from 'yup';

export type IClaimAgentFormData = yup.Asserts<typeof validation>
export type IClaimAgentFormNames = keyof IClaimAgentFormData;