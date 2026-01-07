import * as yup from 'yup';
import { addressValidation } from './Address/validation';
import { processingValidation } from './Processing/validation';
import { paymentSelectorValidation } from './PaymentSelector/validation';
import { spanishPaymentSelectorValidation } from './SpanishPaymentSelector/validation';

export const jurisdictionLetterSchema = yup.object({
    ...addressValidation,
    ...processingValidation,
    ...paymentSelectorValidation,
    ...spanishPaymentSelectorValidation
}).required();