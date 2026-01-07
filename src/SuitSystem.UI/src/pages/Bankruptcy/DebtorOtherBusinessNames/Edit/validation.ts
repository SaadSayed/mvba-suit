import * as Yup from 'yup';
import { validateInput } from '../../../../components/Form/validateSchema';

export const validationSchema = Yup.object({
    DBAs: validateInput(),
    FDBAs: validateInput()
});