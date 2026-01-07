import { Alert } from '../../../../TypeScript/BankruptcyParticipantsReactController.Delete.response';
import { Request } from '../../../../TypeScript/BankruptcyParticipantsReactController.Delete.request';
import { DeleteAPI } from '../../../stores/abstractStores/interfaces';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { deleteAPICheck } from '../../configuration/deleteAPICheck';
import { BankruptcyParticipantAPI } from './constants';

export const deleteParticipant = async (
    data: DeleteAPI,
    participantType?: string //  | 'custom'  | 'claims-agent'   | 'debtor'| 'trustee  | 'ustrustee'
): Promise<Alert> => {
    deleteAPICheck(data);
    const request: Request = {
        ParticipantIds: data.ids
    };

    try {
        switch (participantType) {
            case 'custom': {
                const reponse = await postAPI(
                    BankruptcyParticipantAPI.DeleteCustom,
                    request
                );
                return reponse.data as Alert;
            }

            case 'claims-agent': {
                const reponse = await postAPI(
                    BankruptcyParticipantAPI.DeleteClaimsAgent,
                    request
                );
                return reponse.data as Alert;
            }
            case 'trustee': {
                const reponse = await postAPI(
                    BankruptcyParticipantAPI.DeleteTrustee,
                    request
                );
                return reponse.data as Alert;
            }
            case 'ustrustee': {
                const reponse = await postAPI(
                    BankruptcyParticipantAPI.DeleteUSTrustee,
                    request
                );
                return reponse.data as Alert;
            }
            default: {
                const reponse = await postAPI(
                    BankruptcyParticipantAPI.Delete,
                    request
                );
                return reponse.data as Alert;
            }
        }
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
