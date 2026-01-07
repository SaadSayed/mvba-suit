
import * as yup from 'yup';
import { validateSelect } from '../../../../../components/Form/validateSchema';

export const mergeValidationSchema = yup.object({
    PropertyDescription: validateSelect(),
})