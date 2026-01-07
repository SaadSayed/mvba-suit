
import { IBankruptcyCaseHistory } from '../../../../pages/Bankruptcy/CaseHistory/interface';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyCaseHistoryReactController.List.response';
import { BankruptcyHistoryEventReactModel } from '../../../../TypeScript/BankruptcyHistoryEventReactModel';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseListModel } from '../../utils';
import { BankruptcyHistoryAPI } from './constants';
import { APIToBankruptcyEventHistory } from './transforms';


export const getEventHistory = async (
    id: string
): Promise<IBankruptcyCaseHistory[]> => {
    try {
        const response = await getAPI(`${BankruptcyHistoryAPI.GetEventHistory}${id}`);
        const dataResponse: ReactResponseListModel<BankruptcyHistoryEventReactModel> = response.data
        checkResponseListModel(dataResponse);
        return dataResponse.Items.map(APIToBankruptcyEventHistory)
  
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
