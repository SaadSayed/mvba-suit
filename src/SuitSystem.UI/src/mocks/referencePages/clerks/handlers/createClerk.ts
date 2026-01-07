import { http, HttpResponse } from 'msw';
import { ClerkModel } from '../../../../TypeScript/ClerkModel';
import { Request } from '../../../../TypeScript/ClerksController.Create.request';
import { ReactResponseModel } from '../../../../TypeScript/ClerksController.Create.response';
import Debug from 'debug';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import {
    MOCK_ReactPhoneModel,
    MOCK_ReactUsAddressModel
} from '../../../constants';
import { ClerksAPI } from '../../../../app/api/referencePages/clerks/constants';
import { typeguardAddress } from '../../../utils/typeguardAddress';
import { typeguardPhone } from '../../../utils/typeguardPhone';
const log = Debug('mocks:clerks');

type AddCommentParams = {};

export const createClerk = http.post<
    AddCommentParams,
    Request,
    ReactResponseModel<ClerkModel>
>(ClerksAPI.Create, async ({ params, request }) => {
    const req = await request.json();

    const Item: ClerkModel = {
        CanDownloadLabel: true,
        ClerkType: {
            Key: req.ClerkTypeKey ?? 'County Clerk',
            Description: req.ClerkTypeKey ?? 'County Clerk'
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
        Id: `Test-${Math.random() * 1000}`,
        Name: req.Name,
        Phone: typeguardPhone(req.Phone)
    };
    log('Item: ', Item);
    return HttpResponse.json({
        Item,
        Alert: {
            Text: 'Clerk Created',
            Type: AlertType.Success
        } as Alert,
        AsyncNotifications: []
    });
});
