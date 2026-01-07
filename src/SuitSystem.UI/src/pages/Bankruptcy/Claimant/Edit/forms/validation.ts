import * as yup from 'yup';
import { validateCheckbox, validateInput, validateSelect } from '../../../../../components/Form/validateSchema';

export const validationSchema = yup.object({
    Jurisidiction: validateInput(),
    IsFullClaimant: validateCheckbox('Required'),
    ClientNoticeStatus: validateSelect('Status is required'),
    Comment: validateInput(''),
})
