import * as yup from 'yup';
import { validateRadio } from '../../../../../../components/Form/validateSchema';

const RETURN_ERROR = 'Return Address is required';
const LETTERHEAD_ERROR = 'Letterhead Address is required';
const PHONE_ERROR = 'Letter Phone Number is required';

export const addressValidation = {
    ReturnAddress: validateRadio(RETURN_ERROR),
    LetterheadAddress: validateRadio(LETTERHEAD_ERROR),
    LetterPhoneNumber: validateRadio(PHONE_ERROR)
}