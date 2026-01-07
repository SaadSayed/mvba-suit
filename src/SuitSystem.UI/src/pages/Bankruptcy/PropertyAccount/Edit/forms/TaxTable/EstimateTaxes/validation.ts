

import * as yup from 'yup';
import { validateInput, validateSelect, validateYear } from '../../../../../../../components/Form/validateSchema';

export const validationSchema = yup.object({
    TaxYear: validateYear("Year is required"),
});