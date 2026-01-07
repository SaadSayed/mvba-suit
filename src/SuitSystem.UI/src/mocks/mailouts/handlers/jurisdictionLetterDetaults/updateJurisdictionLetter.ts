import { http, HttpResponse } from 'msw';
import { Request } from "../../../../TypeScript/JurisdictionLetterDefaultsController.Update.request";
import {ReactResponseModel  } from "../../../../TypeScript/JurisdictionLetterDefaultsController.Update.response";

import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import { JurisdictionLetterAPI } from '../../../../app/api/mailout/jurisdictionLetterDefaults/constants';
import { JurisdictionLetterDefaultModel } from '../../../../TypeScript/JurisdictionLetterDefaultModel';
import { transformUpdateRequestToResponse } from './transforms';

type Params = {};

export const updateJurisdictionLetter = http.put<
    Params,
    Request,
    ReactResponseModel<JurisdictionLetterDefaultModel>
>(JurisdictionLetterAPI.Update, async ({ request }) => {
    const req = await request.json();
    const Item = {}
    return HttpResponse.json({
        Item: transformUpdateRequestToResponse(req, req.Id),
        Alert: {
            Text: 'Jurisdiction Letter Default was updated.',
            Type: AlertType.Success
        } as Alert,
        AsyncNotifications: []
    });
});
