import { http, HttpResponse } from 'msw';
import { ReactResponseModel } from '../../../../TypeScript/CommonBankruptcyTrusteesController.Get.response';
import { LIST } from '../constants/LIST';
import { Alert } from '../../../../TypeScript/Alert';
import { CommonBankruptcyTrusteeModel } from '../../../../TypeScript/CommonBankruptcyTrusteeModel';
import { CommonBankruptcyTrusteesAPI } from '../../../../app/api/referencePages/CommonBankruptcyTrustees/constants';

type Parms = {
    id: string;
}
type Request = {};

export const getTrustee = http.get<
    Parms,
    Request,
    ReactResponseModel<CommonBankruptcyTrusteeModel>
>(
    `${CommonBankruptcyTrusteesAPI.Get}:id`,
    (request) => {
        const id =  request.params.id;
        const trustee = LIST.Items.find((trustee) => trustee.Id === id);
        if (!trustee) {
            return HttpResponse.json({
                Item: null,
                Alert: {
                    Text: 'Trustee not found',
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
            Item: {...trustee, CanDownloadLabel: true},
            AsyncNotifications: []
        }, { status: 200});
    }
);
