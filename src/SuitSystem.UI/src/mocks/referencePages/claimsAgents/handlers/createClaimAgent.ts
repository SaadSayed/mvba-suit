import { http, HttpResponse } from 'msw';
import { ReactResponseModel } from '../../../../TypeScript/CommonClaimsAgentsReactController.Create.response';
import { Request } from '../../../../TypeScript/CommonClaimsAgentsReactController.Create.request';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import { ClaimAgentsAPI } from '../../../../app/api/referencePages/ClaimsAgents/constants';
import { transformClaimAgentCreateRequestToClaimAgent } from './transform';
import { CommonClaimsAgentReactModel } from '../../../../TypeScript/CommonClaimsAgentReactModel';

type Params = {};
export const createClaimAgent = http.put<
    Params,
    Request,
    ReactResponseModel<CommonClaimsAgentReactModel>
    >(ClaimAgentsAPI.Create, async ({ params, request }) => {
        const req = await request.json();
        const item = transformClaimAgentCreateRequestToClaimAgent(req);

        return HttpResponse.json({
            Item: item,
            Alert: {
                Text: '',
                Type: AlertType.Success
            } as Alert,
            AsyncNotifications: []
        });
    }
);
