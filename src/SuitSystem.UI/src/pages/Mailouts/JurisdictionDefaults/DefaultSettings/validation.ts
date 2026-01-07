import * as yup from 'yup';
import { contactValidation } from './Forms/Contact/validation';
import { paymentValidation, spanishPaymentValidation } from './Forms/Payment/validation';
import { holdsValidation } from '../../LetterTemplates/LetterTemplate/Forms/Filters/Holds/validation';

export const jurisdictionDefaultValidationSchema = yup.object({
    ...contactValidation,
    ...paymentValidation,
    ...spanishPaymentValidation,
    ...holdsValidation,
    SpecialInstructions: yup.string(),

  
}).required();
