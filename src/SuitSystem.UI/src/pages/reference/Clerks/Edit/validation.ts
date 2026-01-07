import * as yup from 'yup';
import { validateInput, validateSelect } from '../../../../components/Form/validateSchema';
import { faxValidation, phoneValidation } from '../../../../components/Form/PhoneWithExtension/validation';
import { addressValidation } from '../../../../components/Form/Address/validation';


const baseClerkValidation = {
    CourtesyTitle: yup.string(),
    Name: validateInput("Name is required."),
    ...addressValidation,
    ...phoneValidation,
    ...faxValidation,
    LastUpdated: yup.string(),
}

export const validationSchema = yup.object({
    ...baseClerkValidation,
}).required();

export const newValidationSchema = yup.object({
    ClerkCounty: validateSelect('County is required.'),
    ClerkType: validateSelect('Clerk Type is required.'),
    ...baseClerkValidation
}).required();
