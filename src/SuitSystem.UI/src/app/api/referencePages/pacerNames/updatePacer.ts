import { IPacerFormData } from '../../../../pages/reference/PacerNames/Edit/interfaces';
import { IPacer } from '../../../../pages/reference/PacerNames/interfaces';
import { BankruptcyPacerNameCorrectionModel } from '../../../../TypeScript/BankruptcyPacerNameCorrectionModel';
import { Request  } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.Update.request';
import { ReactResponseModel  } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.Update.response';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { PacerAPI } from './constants';
import { APIToPacer } from './transforms/APIToPacer';

export const updatePacer = async (
    data: IPacerFormData,
    id: string
): Promise<IPacer> => {
    try {
        const request: Request = {
            Id: id,
            CorrectedName: data.CorrectedName,
            PacerName: data.PacerName
        }
        const response = await putAPI(PacerAPI.Update, request);
        const dataResponse =
            response.data as ReactResponseModel<BankruptcyPacerNameCorrectionModel>
        checkResponseModel(dataResponse);
        return APIToPacer(dataResponse.Item);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
