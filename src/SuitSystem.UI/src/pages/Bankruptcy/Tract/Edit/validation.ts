import * as yup from 'yup';
import { validateInput, validateSelect } from '../../../../components/Form/validateSchema';
import { addressValidation } from '../../../../components/Form/Address/validation';

export const bankruptcyTractValidationSchema = yup.object({
    TractNumber: validateInput(),
    AccountNumber: validateInput('Account Number is required'),
    PropertyDescription: validateInput(),
    AssessedName: validateInput(),
    PropertyType: validateSelect('Property Type is required'),
    ...addressValidation
})