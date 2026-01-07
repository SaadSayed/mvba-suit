import { http, HttpResponse } from 'msw';
import { Request } from '../../../../TypeScript/CommonBankruptcyTrusteesController.Create.request';
import { ReactResponseModel } from '../../../../TypeScript/CommonBankruptcyTrusteesController.Create.response';
import { Alert } from '../../../../TypeScript/Alert';
import { CommonBankruptcyTrusteeModel } from '../../../../TypeScript/CommonBankruptcyTrusteeModel';
import { CommonBankruptcyTrusteesAPI } from '../../../../app/api/referencePages/CommonBankruptcyTrustees/constants';
import {
    MOCK_ReactPhoneModel,
    MOCK_ReactUsAddressModel
} from '../../../constants';
import { typeguardAddress } from '../../../utils/typeguardAddress';
import { typeguardPhone } from '../../../utils/typeguardPhone';

type Parms = {};

export const createTrustee = http.post<
    Parms,
    Request,
    ReactResponseModel<CommonBankruptcyTrusteeModel>
>(CommonBankruptcyTrusteesAPI.Create, async ({ params, request }) => {
    const req = await request.json();
    const Item: CommonBankruptcyTrusteeModel = {
        CanDownloadLabel: true,
        Id: `Test-${Math.random() * 1000}`,
        Name: req.Name,
        Address: typeguardAddress(req.Address),
        Phone: typeguardPhone(req.Phone),
        Fax: typeguardPhone(req.Fax),
        Email: req.Email ?? ''
    };

    return HttpResponse.json(
        {
            Alert: {
                Text: '',
                Type: 'Success'
            } as Alert,
            Item,
            AsyncNotifications: []
        },
      
        { status: 200 }
    );
});
