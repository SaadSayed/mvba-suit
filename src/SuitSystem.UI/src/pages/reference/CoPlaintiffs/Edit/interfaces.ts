import * as yup from 'yup';
import { validation } from "./validation";

export type CoPlaintiffFormData = yup.Asserts<typeof validation>
export type CoPlaintiffFormNames = keyof CoPlaintiffFormData;