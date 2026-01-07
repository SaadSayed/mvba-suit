import {
    IBankruptcyParticipant,
    IBankruptcyParticipantFormData
} from '../interfaces';
import { createPhoneFormDefaults } from '../../../../components/Form/PhoneWithExtension/createPhoneFormDefaults';
import { createFaxFormDefaults } from '../../../../components/Form/FaxWithExtension/createFaxFormDefaults';
import { createAddressFormDefaults } from '../../../../components/Form/Address/createAddressFormDefaults';

function getCustomParticipantType(
    participant: IBankruptcyParticipant | undefined
): string {
    if (participant?.participantType?.value === 'custom') {
        return participant?.participantType.label ?? '';
    }
    return '';
}

export function getFormDefaults(
    participant: IBankruptcyParticipant | undefined
): IBankruptcyParticipantFormData {
    return {
        CommonTrustee: '', // This property is only used if a user changes a trustee to a common trustee
        CommonClaimsAgent: '', // This property is only used if a user changes a claims agent to a common claims agent
        Name: participant?.name ?? '',
        ParticipantType: participant?.participantType?.value ?? '',
        CustomParticipantType: getCustomParticipantType(participant),
        ...createPhoneFormDefaults(participant?.phone),
        ...createFaxFormDefaults(participant?.fax),
        Email: participant?.email ?? '',
        ServiceType: participant?.serviceType?.value ?? 'mail',
        ...createAddressFormDefaults(participant?.address),
        ProsSe: participant?.isProSe ?? false,
        LinkedAttorneys: participant?.linkedAttorneys ?? [],

        // Debtor only fields
        Ssn: participant?.ssn ?? '',
        CorporateTaxId: participant?.corporateTaxId ?? '',
        AKAs: participant?.akas ? participant?.akas.join('\n') : '',
        FKAs: participant?.fkas ? participant?.fkas.join('\n') : ''
    };
}
