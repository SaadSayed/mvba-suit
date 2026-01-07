import * as yup from 'yup'
import { documentSelectionValidation, documentSingleSelectionValidation } from './validation'

export type IBankrtuptcyDocumentTypeFormData = yup.Asserts<typeof documentSelectionValidation>;
export type IBankrtuptcyDocumentTypeFormNames = keyof IBankrtuptcyDocumentTypeFormData;

// Tempory solution until the API can be updated to allow for multiple document types to be selected.
// TODO:  https://github.com/mvbalaw/mvba-suit/issues/920
export type IBankrtuptcySingleDocumentTypeFormData = yup.Asserts<typeof documentSingleSelectionValidation>;
