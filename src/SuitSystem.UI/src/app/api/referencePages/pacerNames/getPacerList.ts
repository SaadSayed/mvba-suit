import { IPacer } from '../../../../pages/reference/PacerNames/interfaces';
import { BankruptcyPacerNameCorrectionListItemModel } from '../../../../TypeScript/BankruptcyPacerNameCorrectionListItemModel';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyPacerNameCorrectionsController.List.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseListModel } from '../../utils';
import { PacerAPI } from './constants';
import { APIToPacer } from './transforms/APIToPacer';

export const getPacerList = async (): Promise<IPacer[]> => {
    try {
        const response = await getAPI(PacerAPI.List);
        const dataResponse =
            response.data as ReactResponseListModel<BankruptcyPacerNameCorrectionListItemModel>;
        checkResponseListModel(dataResponse);
        return dataResponse.Items.map(APIToPacer);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
