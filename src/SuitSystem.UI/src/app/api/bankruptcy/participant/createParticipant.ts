import {
    IBankruptcyParticipant,
    IBankruptcyParticipantFormData
} from '../../../../pages/Bankruptcy/Participant/interfaces';
import { createCustom } from './createCustom';
import { createClaimsAgent } from './createClaimsAgent';
import { createTrustee } from './createTrustee';
import { createUSTrustee } from './createUSTrustee';

export const createParticipant = async (
    data: IBankruptcyParticipantFormData,
    bankruptcyCaseId: string
): Promise<IBankruptcyParticipant> => {
    switch (data.ParticipantType) {
        case 'custom':
            return await createCustom(data, bankruptcyCaseId);
        case 'claims-agent':
            return await createClaimsAgent(data, bankruptcyCaseId);
        case 'trustee':
            return await createTrustee(data, bankruptcyCaseId);
        case 'us-trustee':
            return await createUSTrustee(data, bankruptcyCaseId);
        default:
            throw new Error('Unsupported participant type');
    }
};
