import { http, HttpResponse } from 'msw';
import { BankruptcyPacerNameCorrectionModel } from '../../../../TypeScript/BankruptcyPacerNameCorrectionModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.Get.response';
import { PacerAPI } from '../../../../app/api/referencePages/pacerNames/constants';
import { LIST } from '../constants/LIST';
import { Alert } from '../../../../TypeScript/Alert';

type Params = {
    id: string;
} 
type Request = {}

export const getPacer = http.get<
    Params,
    Request,
    ReactResponseModel<BankruptcyPacerNameCorrectionModel>
>(
    PacerAPI.Get,
    async (request) => {
        const id =  request.params.id;
        const item = LIST.Items.find((item) => item.Id === id);
        return  HttpResponse.json({
            Alert: {
                Text: '',
                Type: 'Success'
            } as Alert,
            Item: item ?? LIST.Items[0],
            AsyncNotifications: []
        }, { status: 200});
    }
);
