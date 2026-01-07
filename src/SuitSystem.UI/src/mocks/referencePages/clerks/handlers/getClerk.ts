import { http, HttpResponse } from 'msw';

import { CLERKS_LIST } from '../constants/CLERKS_LIST';
import { ReactResponseModel } from '../../../../TypeScript/ClerksController.Get.response';
import { ClerkModel } from '../../../../TypeScript/ClerkModel';
import { Alert } from '../../../../TypeScript/Alert';
import { ClerksAPI } from '../../../../app/api/referencePages/clerks/constants';

type Parms = {
    id: string;
}
type Request = {};


export const getClerk = http.get<
    Parms,
    Request,
    ReactResponseModel<ClerkModel>
>(
    `${ClerksAPI.Get}:id`,
    (request) => {
        const id =  request.params.id;
        const clerk = CLERKS_LIST.Items.find((clerk) => clerk.Id === id);
        if (!clerk) {
            return HttpResponse.json({
                Item: null,
                Alert: {
                    Text: 'Clerk not found',
                    Type: 'Error'
                } as Alert,
                AsyncNotifications: []
            }, { status: 404});
        }
        return HttpResponse.json({
            Alert: {
                Text: '',
                Type: 'Success'
            } as Alert,
            AsyncNotifications: [],
            Item: clerk
        }, { status: 200});
    }
);
