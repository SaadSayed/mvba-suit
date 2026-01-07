import { http, HttpResponse } from 'msw';
import { LIST } from '../constants/LIST';
import { ReactResponseListModel } from '../../../../TypeScript/CommonClaimsAgentsReactController.List.response';
import { ClaimAgentsAPI } from '../../../../app/api/referencePages/ClaimsAgents/constants';
import { CommonClaimsAgentReactModel } from '../../../../TypeScript/CommonClaimsAgentReactModel';

type Params = {};
type Request = {};
export const getClaimAgentList = http.get<
    Params,
    Request,
    ReactResponseListModel<CommonClaimsAgentReactModel>
    >(ClaimAgentsAPI.List, async ({ params }) => {
        return HttpResponse.json(LIST);
    }
);
