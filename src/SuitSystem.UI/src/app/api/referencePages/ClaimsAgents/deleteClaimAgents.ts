
import { Alert } from '../../../../TypeScript/CommonClaimsAgentsReactController.Delete.response';
import { Request } from '../../../../TypeScript/CommonClaimsAgentsReactController.Delete.request';
import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { ClaimAgentsAPI } from './constants';
import { DeleteAPI } from '../../../stores/abstractStores/interfaces';

export const deleteClaimAgents = async (
    props: DeleteAPI
): Promise<Alert> => {
    const request: Request = {
        ItemIds: props.ids as string[],
    };
    try {
        const response = await loadPostAPICall(ClaimAgentsAPI.Delete, request);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
