import { IClaimAgent } from '../../../../pages/reference/claimsAgents/interfaces';
import { ReactResponseModel } from '../../../../TypeScript/CommonClaimsAgentsReactController.Create.response';
import { Request } from '../../../../TypeScript/CommonClaimsAgentsReactController.Create.request';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { ClaimAgentsAPI } from './constants';
import { APIToClaimAgent } from './transforms/APIToClaimAgent';
import { formDataToAPICreate, } from './transforms/formDataToAPIRequest';
import { IClaimAgentFormData } from '../../../../pages/reference/claimsAgents/Edit/interfaces';
import { CommonClaimsAgentReactModel } from '../../../../TypeScript/CommonClaimsAgentReactModel';

export const createClaimAgent = async (
    data: IClaimAgentFormData,
): Promise<IClaimAgent> => {
    const request: Request = formDataToAPICreate(data);

    try {
        const response = await postAPI(ClaimAgentsAPI.Create, request);
        const dataResponse: ReactResponseModel<CommonClaimsAgentReactModel> =
            response.data;
        return  APIToClaimAgent(dataResponse.Item as CommonClaimsAgentReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
