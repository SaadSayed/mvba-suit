import { IBankruptcyPropertyAccount, IBankruptcyPropertyAccountFormData } from '../../../../pages/Bankruptcy/PropertyAccount/interfaces';
import { BankruptcyPropertyAccountReactModel } from '../../../../TypeScript/BankruptcyPropertyAccountReactModel';
import { Request } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.Create.request';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.Create.response';
import { getAPI, loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { BankruptcyPropertyAccountAPI } from './constants';
import { APIToPropertyAccount, formDataToAPICreateRequest } from './transforms';

export const createAccount = async (
    data: IBankruptcyPropertyAccountFormData,
    tractId: string,
): Promise<IBankruptcyPropertyAccount> => {
    try {
        const request = formDataToAPICreateRequest(data, tractId);
        const response = await loadPostAPICall(BankruptcyPropertyAccountAPI.Create, request);
        const dataResponse: ReactResponseModel<BankruptcyPropertyAccountReactModel> =
            response.data;
        return  APIToPropertyAccount(dataResponse.Item as BankruptcyPropertyAccountReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
