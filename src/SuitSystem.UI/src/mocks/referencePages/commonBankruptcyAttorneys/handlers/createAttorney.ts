import { http, HttpResponse } from 'msw';

import { ReactResponseModel } from '../../../../TypeScript/CommonBankruptcyAttorneysController.Create.response';
import { Request } from '../../../../TypeScript/CommonBankruptcyAttorneysController.Create.request';
import { Alert } from '../../../../TypeScript/Alert';
import { CommonBankruptcyAttorneyModel } from '../../../../TypeScript/CommonBankruptcyAttorneyModel';
import { CommonBankruptcyAttorneyAPI } from '../../../../app/api/referencePages/CommonBankruptcyAttorneys/constants';
import { MOCK_ReactPhoneModel, MOCK_ReactUsAddressModel } from '../../../constants';
import { typeguardAddress } from '../../../utils/typeguardAddress';
import { typeguardPhone } from '../../../utils/typeguardPhone';

type Parms = {
    
}

export const createAttorney = http.post<
    Parms,
    Request,
    ReactResponseModel<CommonBankruptcyAttorneyModel>
>(
    CommonBankruptcyAttorneyAPI.Create,
   async ({params, request}) => {
        const req = await request.json();
    const Item: CommonBankruptcyAttorneyModel = {
        CanDownloadLabel: true,
        Id: `Test-${Math.random() * 1000}`,
        Name: req.Name,
        FirmName: req.FirmName ?? '',
         Address: typeguardAddress(req.Address),
        Phone: typeguardPhone(req.Phone),
        Fax: typeguardPhone(req.Fax),
        Email: req.Email ?? '',
    }
        
        return HttpResponse.json({
            Alert: {
                Text: '',
                Type: 'Success'
            } as Alert,
            Item,
            AsyncNotifications: []
        }, { status: 200});
    }
);
