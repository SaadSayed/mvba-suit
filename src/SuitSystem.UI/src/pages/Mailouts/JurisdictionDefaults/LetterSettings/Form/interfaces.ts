import * as yup from 'yup';
import { jurisdictionLetterSchema } from "./validation";

export type IJurisdictionLetterFormData = yup.Asserts<typeof jurisdictionLetterSchema>;
export type IJurisdictionLetterFormNames = keyof IJurisdictionLetterFormData;