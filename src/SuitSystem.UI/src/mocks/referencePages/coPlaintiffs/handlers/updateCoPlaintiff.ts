import { http, HttpResponse } from 'msw';

import { COPLAINTIFF_LIST } from '../constants/COPLAINTIFF_LIST';
import { Request  } from "../../../../TypeScript/CoPlaintiffsController.Update.request";
import {ReactResponseModel } from "../../../../TypeScript/CoPlaintiffsController.Update.response";
import { CommonCoPlaintiffModel } from '../../../../TypeScript/CommonCoPlaintiffModel';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import { CoPlaintiffsAPI } from '../../../../app/api/referencePages/coPlaintiffs/constants';
import { COPLAINTIFF } from '../constants/COPLAINTIFF';

type Params = {
    id: string;
}

export const updateCoPlaintff = http.post<
    Params,
    Request,
    ReactResponseModel<CommonCoPlaintiffModel> 
>(
    CoPlaintiffsAPI.Update,
    ({params, request}) => {
        const { id } = params;
        const coPlaintiff = COPLAINTIFF_LIST.Items.find((p) => p.Id  === id);
       const updated = { ...COPLAINTIFF.Item, ...coPlaintiff}
        return HttpResponse.json({
            Item: updated,
            Alert: {
                Text: 'Co-Plaintiff Updated',
                Type: AlertType.Success
            } as Alert,
            AsyncNotifications: []
        });
    }
);
