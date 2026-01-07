import { http, HttpResponse } from 'msw';

import { COPLAINTIFF_LIST } from '../constants/COPLAINTIFF_LIST';
import {ReactResponseModel } from "../../../../TypeScript/CoPlaintiffsController.Get.response"
import { CommonCoPlaintiffModel } from '../../../../TypeScript/CommonCoPlaintiffModel';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import { COPLAINTIFF } from '../constants/COPLAINTIFF';
import { CoPlaintiffsAPI } from '../../../../app/api/referencePages/coPlaintiffs/constants';

type Params = {
    id: string;
}
type Request = {}

export const getCoPlaintff = http.get<
    Params,
    Request,
   ReactResponseModel<CommonCoPlaintiffModel> 
>(
    `${CoPlaintiffsAPI.Get}:id`,
    ({params, request}) => {
        const { id } = params;
        const coPlaintiff = COPLAINTIFF_LIST.Items.find((p) => p.Id  === id);
        const updated = { ...COPLAINTIFF.Item, ...coPlaintiff}
        return HttpResponse.json({
            Item: updated,
            Alert: {
                Text: '',
                Type: AlertType.Success
            } as Alert,
            AsyncNotifications: []
        });
    }
);
