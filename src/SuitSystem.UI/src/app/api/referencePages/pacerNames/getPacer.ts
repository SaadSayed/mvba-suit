import { IPacer } from '../../../../pages/reference/PacerNames/interfaces';
import { BankruptcyPacerNameCorrectionModel } from '../../../../TypeScript/BankruptcyPacerNameCorrectionModel';
import { ReactResponseModel  } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.Get.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { PacerAPI } from './constants';
import { APIToPacer } from './transforms/APIToPacer';

export const getPacer = async (id: string): Promise<IPacer> => {
    try {
        const response = await getAPI(`${PacerAPI.Get}${id}`);
        const dataResponse =
            response.data as ReactResponseModel<BankruptcyPacerNameCorrectionModel>
        checkResponseModel(dataResponse);
        return APIToPacer(dataResponse.Item);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
