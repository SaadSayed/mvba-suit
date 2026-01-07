import { http, HttpResponse } from 'msw';
import { WorkOrderAPI } from '../../../../app/api/mailout/workOrders/constants';
import { Alert } from '../../../../TypeScript/MassMailController.Generate.response';

type Params = {};
type Request = {};

export const generateMassmail = http.post<Params, Request, Alert>(
    WorkOrderAPI.GenerateMassmail,
    () => {
        return HttpResponse.json({
            Type: 'danger',
            Text: "Invalid run type 'Run'"
        } as Alert);
    }
);
