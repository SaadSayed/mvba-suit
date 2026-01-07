import { IClaimAgent } from '../../../../pages/reference/claimsAgents/interfaces';
import { CommonClaimsAgentReactModel } from '../../../../TypeScript/CommonClaimsAgentReactModel';
import { ReactResponseListModel } from '../../../../TypeScript/CommonClaimsAgentsReactController.List.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { ClaimAgentsAPI } from './constants';
import { APIToClaimAgent } from './transforms/APIToClaimAgent';

export const getClaimAgentList = async (): Promise<IClaimAgent[]> => {
    try {
        const response = await getAPI(ClaimAgentsAPI.List);
        const dataResponse: ReactResponseListModel<CommonClaimsAgentReactModel> =
            response.data;
        return dataResponse.Items.map(APIToClaimAgent);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
