import * as yup from 'yup';
import {
    validateCheckbox,
    validateEmail,
    validateInput,
    validateMultiSelect
} from '../../../../components/Form/validateSchema';
import { addressValidation } from '../../../../components/Form/Address/validation';
import { faxValidation, phoneValidation } from '../../../../components/Form/PhoneWithExtension/validation';

export const bankruptcyDebtorValidation = yup.object({
    Name: validateInput('Debtor name is required'),
    ParticipantType: validateInput('Participant Type is required'),
    Ssn: validateInput(),
    CorporateTaxId: validateInput(),
    ...phoneValidation,
    ...faxValidation,
    Email: validateEmail(),
    ServiceType: validateInput(),
    AKAs: validateInput(),
    FKAs: validateInput(),
    ProsSe: validateCheckbox('Pro Se is required'),
    ...addressValidation,
    LinkedAttorneys: validateMultiSelect()
});
