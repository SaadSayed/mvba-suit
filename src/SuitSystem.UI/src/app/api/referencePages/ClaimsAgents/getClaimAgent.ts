import { IClaimAgent } from '../../../../pages/reference/claimsAgents/interfaces';
import { CommonClaimsAgentReactModel } from '../../../../TypeScript/CommonClaimsAgentReactModel';
import { ReactResponseModel } from '../../../../TypeScript/CommonClaimsAgentsReactController.Get.response';

import { getAPI } from '../../configuration/axiosMethodCalls';
import { ClaimAgentsAPI } from './constants';
import { APIToClaimAgent } from './transforms/APIToClaimAgent';

export const getClaimAgent = async (
    id: string,
): Promise<IClaimAgent> => {
    try {
        const response = await getAPI(`${ClaimAgentsAPI.Get}${id}`);
        const dataResponse: ReactResponseModel<CommonClaimsAgentReactModel> =
            response.data;
        return  APIToClaimAgent(dataResponse.Item as CommonClaimsAgentReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
