import * as yup from 'yup'; 
import { validateCheckbox, validateEmail, validateInput, validateListOptionArray, validateMultiSelect, validateSelect } from '../../../../components/Form/validateSchema';
import { faxValidation, phoneValidation } from '../../../../components/Form/PhoneWithExtension/validation';
import { addressValidation } from '../../../../components/Form/Address/validation';

export const bankruptcyParticipantValidation = yup.object({
    Name: validateInput('Participant Name is required'),
    ParticipantType: validateInput('Participant Type is required'),

   ...addressValidation,
   ProsSe: validateCheckbox('Pro Se is required'),
   LinkedAttorneys: validateMultiSelect(),

   // Debtor only fields 
   Ssn: validateInput(),
   CorporateTaxId: validateInput(),
   AKAs: validateInput(),
   FKAs: validateInput(),

   // Trustee, US Trustee, Claim Agent, Debtor, and Custom Only Flieds 
   ...phoneValidation,
   ...faxValidation,
   Email: validateEmail(),
   ServiceType: validateInput(),

   // Customer Particpant Only Field 
   CustomParticipantType: validateInput(),

   // Trustee Only Field 
   CommonTrustee: validateSelect(),

   // Claim Agent Only Field
   CommonClaimsAgent: validateSelect(),
});