import { addressValidation } from "../../../../components/Form/Address/validation";
import { emailValidation } from "../../../../components/Form/Email/validation";
import { faxValidation, phoneValidation } from "../../../../components/Form/PhoneWithExtension/validation";
import { validateInput } from "../../../../components/Form/validateSchema";
import * as yup from 'yup';

export const validation = yup.object({
    Name: validateInput("Name is required."),
    FirmName: validateInput(),
    ...phoneValidation,
    ...faxValidation,
    ...emailValidation,
    ...addressValidation,
});
