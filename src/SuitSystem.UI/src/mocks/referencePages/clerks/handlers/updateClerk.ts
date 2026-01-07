import { http, HttpResponse } from 'msw';
import { ClerkModel } from '../../../../TypeScript/ClerkModel';
import { Request } from '../../../../TypeScript/ClerksController.Update.request';
import { ReactResponseModel } from '../../../../TypeScript/ClerksController.Update.response';
import Debug from 'debug';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import { ClerksAPI } from '../../../../app/api/referencePages/clerks/constants';
import { typeguardAddress } from '../../../utils/typeguardAddress';
import { typeguardPhone } from '../../../utils/typeguardPhone';
const log = Debug('mocks:clerks');

type AddCommentParams = {};

export const updateClerk = http.put<
    AddCommentParams,
    Request,
    ReactResponseModel<ClerkModel>
>(ClerksAPI.Update, async ({ params, request }) => {
    const req = await request.json();

    const Item: ClerkModel = {
        CanDownloadLabel: true,
        ClerkType: {
            Key: 'County Clerk',
            Description: 'County Clerk'
        },
        County: {
            Key: 'Anderson',
            Description: 'Anderson'
        },
        DateLastUpdated: new Date().toISOString(),
        LastUpdatedBy: { Key: 'MattMurdock', Description: 'Matt Murdock' },
        Address: typeguardAddress(req.Address),
        CourtesyTitleType: {
            Key: req.CourtesyTitleTypeKey ?? 'Ms.',
            Description: req.CourtesyTitleTypeKey ?? 'Ms.'
        },
        Fax: typeguardPhone(req.Fax),
        Id: req.Id,
        Name: req.Name,
        Phone: typeguardPhone(req.Phone)
    };

    return HttpResponse.json({
        Item,
        Alert: {
            Text: 'Clerk Created',
            Type: AlertType.Success
        } as Alert,
        AsyncNotifications: []
    });
});
