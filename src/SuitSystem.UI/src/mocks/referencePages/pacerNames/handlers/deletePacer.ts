import { http, HttpResponse } from 'msw';
import { Alert } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.Delete.response';
import { Request } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.Delete.request';
import { PacerAPI } from '../../../../app/api/referencePages/pacerNames/constants';
import { AlertType } from '../../../../app/interfaces/AlertType';

type Params = {
}

export const deletePacer = http.post<
    Params,
    Request,
   Alert
>(
    PacerAPI.Update,
    async () => {
        return HttpResponse.json({
            Text: 'Pacer name correct deleted',
            Type: AlertType.Success
        } as Alert);
    }
);
