import { http, HttpResponse } from 'msw';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.Create.response';
import { Request } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.Create.request';
import { PacerAPI } from '../../../../app/api/referencePages/pacerNames/constants';
import { Alert } from '../../../../TypeScript/Alert';
import { BankruptcyPacerNameCorrectionModel } from '../../../../TypeScript/BankruptcyPacerNameCorrectionModel';

type Params = {
} 

export const createPacer = http.put<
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
                Id:  `Test-${Math.random() * 1000}`,
                PacerName: req.PacerName,
                CorrectedName: req.CorrectedName
            },
            AsyncNotifications: []
        }, { status: 200});
    }
);
