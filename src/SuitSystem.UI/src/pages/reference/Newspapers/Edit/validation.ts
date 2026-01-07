import * as yup from 'yup';
import Form from '../../../../components/Form';
import { INewspaper } from '../INewspaper';
import Debug from 'debug';
import {
    validateInput,
    validateSelect,
    validatePhoneNumber
} from '../../../../components/Form/validateSchema';
import { addressValidation } from '../../../../components/Form/Address/validation';
import {
    faxValidation,
    phoneValidation
} from '../../../../components/Form/PhoneWithExtension/validation';
import { emailValidation } from '../../../../components/Form/Email/validation';
const log = Debug('pages:reference:Newspapers:NewNewspaper:validation');

export const validationSchema = yup
    .object({
        PublicationCounty: validateSelect('County is required.'),
        Name: validateInput('Name is required.'),
        PublicationDay: validateInput(),
        ContactName: validateInput(),
        ...addressValidation,
        ...phoneValidation,
        ...faxValidation,
        ...emailValidation,
        Comment: validateInput()
    })
export type INewspaperFormData = yup.Asserts<typeof validationSchema>;
export type INewspaperFormNames = keyof INewspaperFormData;

export const NEW_FORM_DEFAULTS: INewspaperFormData = {
    PublicationCounty: '',
    Name: '',
    PublicationDay: '',
    ContactName: '',
    CareOf: '',
    Street: '',
    City: '',
    State: '',
    ZipCode: '',
    ZipPlus: '',
    PhoneNumber: '',
    PhoneExtension: '',
    FaxNumber: '',
    FaxExtension: '',
    Email: '',
    Comment: ''
};

export function convertNewspaperListItemToDefaultValues(
    newspaper: INewspaper
): INewspaperFormData {
    log('convert newspaper list item to default values: ', newspaper);
    if (!newspaper) {
        return NEW_FORM_DEFAULTS;
    }
    return {
        // This is the publication county. NOT the address county.
        PublicationCounty: newspaper?.county?.value ?? '',
        Name: newspaper?.name,
        PublicationDay: newspaper?.publicationDay ?? '',
        ContactName: newspaper?.contactName ?? '',
        CareOf: newspaper?.address.careOf ?? '',
        Street: newspaper?.address.street ?? '',
        City: newspaper?.address.city ?? '',
        State: newspaper?.address.state?.value ?? '',
        ZipCode: newspaper?.address.zipCode ?? '',
        ZipPlus: newspaper?.address.zipPlus ?? '',
        PhoneNumber: newspaper?.phone.number,
        PhoneExtension: newspaper?.phone.extension ?? '',
        FaxNumber: newspaper?.fax.number,
        FaxExtension: newspaper?.fax.extension ?? '',
        Email: newspaper?.email ?? '',
        Comment: newspaper?.comment ?? ''
    };
}
