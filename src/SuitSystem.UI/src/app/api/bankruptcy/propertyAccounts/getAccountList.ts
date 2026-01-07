import { IBankruptcyPropertyAccount } from '../../../../pages/Bankruptcy/PropertyAccount/interfaces';
import { BankruptcyPropertyAccountReactModel } from '../../../../TypeScript/BankruptcyPropertyAccountReactModel';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.List.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyPropertyAccountAPI } from './constants';
import { APIToPropertyAccount } from './transforms';

export const getAccounList = async (
    tractId: string,
): Promise<IBankruptcyPropertyAccount[]> => {
    try {
        const response = await getAPI(`${BankruptcyPropertyAccountAPI.List}${tractId}`);
        const dataResponse: ReactResponseListModel<BankruptcyPropertyAccountReactModel> =
            response.data;
        return dataResponse.Items.map(APIToPropertyAccount);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
