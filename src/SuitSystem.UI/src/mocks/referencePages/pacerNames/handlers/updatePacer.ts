import { http, HttpResponse } from 'msw';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.Update.response';
import { Request } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.Update.request';
import { PacerAPI } from '../../../../app/api/referencePages/pacerNames/constants';
import { Alert } from '../../../../TypeScript/Alert';
import { BankruptcyPacerNameCorrectionModel } from '../../../../TypeScript/BankruptcyPacerNameCorrectionModel';

type Params = {
} 

export const updatePacer = http.put<
    Params,
    Request,
    ReactResponseModel<BankruptcyPacerNameCorrectionModel>
>(
    PacerAPI.Update,
    async ({request}) => {
        const req = await request.json();
        return  HttpResponse.json({
            Alert: {
                Text: '',
                Type: 'Success'
            } as Alert,
            Item: {
                Id: req.Id,
                PacerName: req.PacerName,
                CorrectedName: req.CorrectedName
            },
            AsyncNotifications: []
        }, { status: 200});
    }
);
