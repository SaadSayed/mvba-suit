import * as yup from 'yup';
import { validateInput } from '../../../../components/Form/validateSchema';

export const pacerValidation = yup.object({
    PacerName: validateInput('Pacer Name is required'),
    CorrectedName: validateInput('Corrected Name is required')
})