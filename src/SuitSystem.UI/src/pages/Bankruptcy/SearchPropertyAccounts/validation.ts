import * as yup from 'yup';
import { validateCheckbox, validateInput, validateSelect } from '../../../components/Form/validateSchema';

export const searchPropertyAccountsValidationSchema = yup.object({
    Jurisdiction: validateSelect(),
    Name: validateInput(),
    AccountNumber: validateInput(),
    GeoNumber: validateInput(),
    IncludeZeroDue: validateCheckbox(),
});
