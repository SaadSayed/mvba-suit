import { http, HttpResponse } from 'msw';
import { Request } from '../../../../TypeScript/CommonClaimsAgentsReactController.Delete.request';
import { Alert } from '../../../../TypeScript/CommonClaimsAgentsReactController.Delete.response';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { ClaimAgentsAPI } from '../../../../app/api/referencePages/ClaimsAgents/constants';

type AddCommentParams = {};
export const deleteClaimAgents = http.delete<AddCommentParams, Request, Alert>(
    ClaimAgentsAPI.Delete,
    async () => {
        return HttpResponse.json({
            Text: 'Claim Agent(s) Deleted',
            Type: AlertType.Success
        } as Alert);
    }
);
