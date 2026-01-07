

import * as yup from 'yup';
import { validateInput, validateSelect, validateYear } from '../../../../../../../components/Form/validateSchema';

export const validationSchema = yup.object({
    TaxCalculationMonth: validateSelect('Month is required'),
    TaxCalculationYear: validateYear("Year is required"),
});