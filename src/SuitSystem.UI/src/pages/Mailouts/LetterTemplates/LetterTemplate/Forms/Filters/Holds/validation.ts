import * as yup from 'yup';
import { validateMultiSelect } from '../../../../../../../components/Form/validateSchema';

export const holdsValidation = {
    Holds: validateMultiSelect()
}

export const holdsValidationSchema = yup.object(holdsValidation);