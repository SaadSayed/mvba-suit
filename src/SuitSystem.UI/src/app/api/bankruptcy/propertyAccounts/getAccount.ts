import { IBankruptcyPropertyAccount } from '../../../../pages/Bankruptcy/PropertyAccount/interfaces';
import { BankruptcyPropertyAccountReactModel } from '../../../../TypeScript/BankruptcyPropertyAccountReactModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.Get.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyPropertyAccountAPI } from './constants';
import { APIToPropertyAccount } from './transforms';

export const getAccount = async (
    id: string,
): Promise<IBankruptcyPropertyAccount> => {
    try {
        const response = await getAPI(`${BankruptcyPropertyAccountAPI.Get}${id}`);
        const dataResponse: ReactResponseModel<BankruptcyPropertyAccountReactModel> =
            response.data;
        return  APIToPropertyAccount(dataResponse.Item as BankruptcyPropertyAccountReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
