import { IClaimAgent } from '../../../../pages/reference/claimsAgents/interfaces';
import { ReactResponseModel } from '../../../../TypeScript/CommonClaimsAgentsReactController.Update.response';
import { Request } from '../../../../TypeScript/CommonClaimsAgentsReactController.Update.request';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { ClaimAgentsAPI } from './constants';
import { APIToClaimAgent } from './transforms/APIToClaimAgent';
import { formDataToAPIUpdate } from './transforms/formDataToAPIRequest';
import { IClaimAgentFormData } from '../../../../pages/reference/claimsAgents/Edit/interfaces';
import { CommonClaimsAgentReactModel } from '../../../../TypeScript/CommonClaimsAgentReactModel';

export const updateClaimAgent = async (
    data: IClaimAgentFormData,
    id: string,
): Promise<IClaimAgent> => {
    const request: Request = formDataToAPIUpdate(data, id);

    try {
        const response = await putAPI(ClaimAgentsAPI.Update, request);
        const dataResponse: ReactResponseModel<CommonClaimsAgentReactModel> =
            response.data;
        return  APIToClaimAgent(dataResponse.Item as CommonClaimsAgentReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
