import * as yup from 'yup';
import { validateCheckbox, validateEmail, validateInput, validateMultiSelect, validateSelect } from '../../../../../components/Form/validateSchema';
import { faxValidation, phoneValidation } from '../../../../../components/Form/PhoneWithExtension/validation';
import { addressValidation } from '../../../../../components/Form/Address/validation';

export const bankruptcyAttorneyValidation = yup.object({
    // https://github.com/mvbalaw/mvba-suit/issues/577#issuecomment-2718706828
    CommonAttorney: validateSelect(),
    Name: validateInput("Attorney Name is required"),
    FirmName: validateInput(),
    ...phoneValidation,
    ...faxValidation,
    Email: validateEmail(),
    ...addressValidation,
    // https://github.com/mvbalaw/mvba-suit/issues/577#issuecomment-2718711608
    // ProsSe: validateCheckbox('Pro Se is required'), 
    ServiceType: validateInput(),
    Inactive: validateCheckbox('Status is required'),
    LinkedParticipants: validateMultiSelect(),
});