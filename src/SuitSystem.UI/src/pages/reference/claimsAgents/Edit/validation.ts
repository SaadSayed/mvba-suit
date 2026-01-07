import { Agent } from 'http';
import * as yup from 'yup';
import { validateInput, validateSelect, validateZipCode, validateZipPlus } from '../../../../components/Form/validateSchema';
import { phoneValidation } from '../../../../components/Form/PhoneWithExtension/validation';

export const validation = yup.object({
    AgentName: validateInput("Agent Name is required."),
    MailAddressCareOf: validateInput(),
    MailAddressStreet: validateInput(),
    MailAddressCity: validateInput(),
    MailAddressState: validateSelect(),
    MailAddressZipCode: validateZipCode,
    MailAddressZipPlus: validateZipPlus,
    ShippingAddressCareOf: validateInput(),
    ShippingAddressStreet: validateInput(),
    ShippingAddressCity: validateInput(),
    ShippingAddressState: validateSelect(),
    ShippingAddressZipCode: validateZipCode,
    ShippingAddressZipPlus: validateZipPlus,
    ...phoneValidation,
    Website: yup.string().url(),
});
