import { http, HttpResponse } from 'msw';
import { ReactResponseModel } from '../../../../TypeScript/CommonBankruptcyAttorneysController.Get.response';
import { LIST } from '../constants/LIST';
import { Alert } from '../../../../TypeScript/Alert';
import { CommonBankruptcyAttorneyModel } from '../../../../TypeScript/CommonBankruptcyAttorneyModel';
import { CommonBankruptcyAttorneyAPI } from '../../../../app/api/referencePages/CommonBankruptcyAttorneys/constants';

type Parms = {
    id: string;
}
type Request = {};


export const getAttorney = http.get<
    Parms,
    Request,
    ReactResponseModel<CommonBankruptcyAttorneyModel>
>(
    `${CommonBankruptcyAttorneyAPI.Get}:id`,
    (request) => {
        const id =  request.params.id;
        const attorney = LIST.Items.find((attorney) => attorney.Id === id);
        if (!attorney) {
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
            Item: {...attorney, CanDownloadLabel: true}
        }, { status: 200});
    }
);
