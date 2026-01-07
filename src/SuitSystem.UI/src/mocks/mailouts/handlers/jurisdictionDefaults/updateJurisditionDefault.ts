import { http, HttpResponse } from 'msw';
import { JurisdictionDefaultAPI } from '../../../../app/api/mailout/jurisdictionDefaults/constants';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import { JurisdictionDefaultModel } from '../../../../TypeScript/JurisdictionDefaultModel';
import { Request } from '../../../../TypeScript/JurisdictionDefaultsController.Update.request';
import { ReactResponseModel } from '../../../../TypeScript/JurisdictionDefaultsController.Update.response';
import { tranformRequestToResponse } from './transform';


type Params = {}

export const updateJurisdictionDefault = http.put<
    Params,
    Request,
    ReactResponseModel<JurisdictionDefaultModel> 
>(
    JurisdictionDefaultAPI.Update,
    async ({request}) => {
        const req = await request.json();
        const Item = tranformRequestToResponse(req);
        return HttpResponse.json({
            Item,
            Alert: {
                Text: 'Jurisdiction default updated successfully.',
                Type: AlertType.Success
            } as Alert,
            AsyncNotifications: []
        });
    }
);
