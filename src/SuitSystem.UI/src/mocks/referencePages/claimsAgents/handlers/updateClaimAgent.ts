import { http, HttpResponse } from 'msw';
import { ReactResponseModel } from '../../../../TypeScript/CommonClaimsAgentsReactController.Update.response';
import { Request } from '../../../../TypeScript/CommonClaimsAgentsReactController.Update.request';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import { ClaimAgentsAPI } from '../../../../app/api/referencePages/ClaimsAgents/constants';
import { transformClaimAgentUpdateRequestToClaimAgent } from './transform';
import { CommonClaimsAgentReactModel } from '../../../../TypeScript/CommonClaimsAgentReactModel';

type Params = {};

export const updateClaimAgent = http.put<
    Params,
    Request,
    ReactResponseModel<CommonClaimsAgentReactModel>
>(ClaimAgentsAPI.Update, async ({ params, request }) => {
    const req = await request.json();

    const item = transformClaimAgentUpdateRequestToClaimAgent(req);

    return HttpResponse.json({
        Item: item,
        Alert: {
            Text: '',
            Type: AlertType.Success
        } as Alert,
        AsyncNotifications: []
    });
});
