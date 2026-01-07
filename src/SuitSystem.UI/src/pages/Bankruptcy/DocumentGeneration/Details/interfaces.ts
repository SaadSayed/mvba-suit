import * as yup from 'yup'
import { documentDetailsValidationSchema } from './validation'

export type IBankrtuptcyDocumentDetailsFormData = yup.Asserts<typeof documentDetailsValidationSchema>
export type IBankrtuptcyDocumentDetailsFormNames = keyof IBankrtuptcyDocumentDetailsFormData

export interface IDocumentGenerationFormDefaultsConfiguration {
    attorneyId?: string;
}
