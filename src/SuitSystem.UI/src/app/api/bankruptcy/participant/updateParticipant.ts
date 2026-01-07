import {
    IBankruptcyParticipant,
    IBankruptcyParticipantFormData
} from '../../../../pages/Bankruptcy/Participant/interfaces';
import { updateCustom } from './updateCustom';
import { updateClaimsAgent } from './updateClaimsAgent';
import { updateTrustee } from './updateTrustee';
import { updateUSTrustee } from './updateUSTrustee';

export const updateParticipant = async (
    data: IBankruptcyParticipantFormData,
    id: string
): Promise<IBankruptcyParticipant> => {
    switch(data.ParticipantType) {
        case 'custom':
            return await updateCustom(data, id);
        case 'claims-agent':
            return await updateClaimsAgent(data, id);
        case 'trustee':
            return await updateTrustee(data, id);
        case 'ustrustee':
            return await updateUSTrustee(data, id);
        default:
            throw new Error('Invalid ParticipantType');
    }
};
