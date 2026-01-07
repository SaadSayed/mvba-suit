import * as yup from 'yup'
import { bankruptcyCourtValidation } from './validation'

export type IBankruptcyCourtFormData = yup.Asserts<typeof bankruptcyCourtValidation>
export type IBankruptcyCourtFormNames = keyof IBankruptcyCourtFormData;