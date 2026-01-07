import { IBankruptcyTract, IBankruptcyTractFormData } from '../../../../pages/Bankruptcy/Tract/interfaces';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyTractsReactController.CreateTracts.response';
import { Request } from '../../../../TypeScript/BankruptcyTractsReactController.CreateTracts.request';
import { BankruptcyTractReactModel } from '../../../../TypeScript/BankruptcyTractReactModel';
import { loadPostAPICall, postAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyTractAPI } from './constants';
import { APIToTract, formDataToAPICreateRequest } from './transforms';

export const createFromPropertyAccounts = async (
    propertyAccountIds: string[],
    bankruptcyCaseId: string,
): Promise<IBankruptcyTract[]> => {
    const request: Request = {
        EnterprisePropertyAccountIds: propertyAccountIds,
        BankruptcyCaseId: bankruptcyCaseId
    }
    try {
        const response = await postAPI(BankruptcyTractAPI.CreateFromPropertyAccounts, request);
        const dataResponse:  ReactResponseListModel<BankruptcyTractReactModel> =
            response.data;
        return  dataResponse.Items.map(APIToTract)
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
