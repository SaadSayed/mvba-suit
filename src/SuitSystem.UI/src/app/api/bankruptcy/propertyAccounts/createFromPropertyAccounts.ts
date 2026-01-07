import { IBankruptcyPropertyAccount } from '../../../../pages/Bankruptcy/PropertyAccount/interfaces';
import { BankruptcyPropertyAccountReactModel } from '../../../../TypeScript/BankruptcyPropertyAccountReactModel';
import { Request } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.CreateMultiple.request';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.CreateMultiple.response';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyPropertyAccountAPI } from './constants';
import { APIToPropertyAccount } from './transforms';

export const createFromPropertyAccounts = async (
    propertyAccountIds: string[],
    tractId: string,
): Promise<IBankruptcyPropertyAccount[]> => {
    const request: Request = {
        EnterprisePropertyAccountIds: propertyAccountIds,
        BankruptcyTractId: tractId
    }
    try {
        const response = await postAPI(BankruptcyPropertyAccountAPI.CreateFromPropertyAccounts, request);
        const dataResponse:  ReactResponseListModel<BankruptcyPropertyAccountReactModel>=
            response.data;
        return  dataResponse.Items.map(APIToPropertyAccount)
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
