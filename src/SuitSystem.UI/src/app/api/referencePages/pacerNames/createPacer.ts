import { IPacerFormData } from '../../../../pages/reference/PacerNames/Edit/interfaces';
import { IPacer } from '../../../../pages/reference/PacerNames/interfaces';
import { BankruptcyPacerNameCorrectionModel } from '../../../../TypeScript/BankruptcyPacerNameCorrectionModel';
import { Request  } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.Create.request';
import { ReactResponseModel  } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.Create.response';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { PacerAPI } from './constants';
import { APIToPacer } from './transforms/APIToPacer';

export const createPacer = async (
    data: IPacerFormData,
): Promise<IPacer> => {
    try {
        const request: Request = {
            CorrectedName: data.CorrectedName,
            PacerName: data.PacerName
        }
        const response = await postAPI(PacerAPI.Create, request);
        const dataResponse =
            response.data as ReactResponseModel<BankruptcyPacerNameCorrectionModel>
        checkResponseModel(dataResponse);
        return APIToPacer(dataResponse.Item);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
