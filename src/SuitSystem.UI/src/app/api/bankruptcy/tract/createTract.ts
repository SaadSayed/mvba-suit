import { IBankruptcyTract, IBankruptcyTractFormData } from '../../../../pages/Bankruptcy/Tract/interfaces';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyTractsReactController.Create.response';
import { BankruptcyTractReactModel } from '../../../../TypeScript/BankruptcyTractReactModel';
import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { BankruptcyTractAPI } from './constants';
import { APIToTract, formDataToAPICreateRequest } from './transforms';

export const createTract = async (
    data: IBankruptcyTractFormData,
    bankruptcyCaseId: string,
): Promise<IBankruptcyTract> => {
    const request = formDataToAPICreateRequest(data, bankruptcyCaseId);
    try {
        const response = await loadPostAPICall(BankruptcyTractAPI.Create, request);
        const dataResponse: ReactResponseModel<BankruptcyTractReactModel> =
            response.data;
        return  APIToTract(dataResponse.Item as BankruptcyTractReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
