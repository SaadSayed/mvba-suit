import { http, HttpResponse } from 'msw';
import { LIST } from '../constants/LIST';
import { ReactResponseModel } from '../../../../TypeScript/CommonClaimsAgentsReactController.Get.response';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import { ClaimAgentsAPI } from '../../../../app/api/referencePages/ClaimsAgents/constants';
import { CommonClaimsAgentReactModel } from '../../../../TypeScript/CommonClaimsAgentReactModel';

type Params = {
    id: string;
};
type Request = {};
export const getClaimAgent = http.get<
    Params,
    Request,
    ReactResponseModel<CommonClaimsAgentReactModel>
>(`${ClaimAgentsAPI.Get}:id`, async ({ params }) => {
    const { id } = params;
    const agent = LIST.Items.find((agent) => agent.Id === id);
    const res = agent ?? LIST.Items[0];

    return HttpResponse.json({
        Item: res,
        Alert: {
            Text: '',
            Type: AlertType.Success
        } as Alert,
        AsyncNotifications: []
    });
});
