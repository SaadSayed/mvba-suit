import { ReactResponseModel } from '../../../../TypeScript/BankruptcyCaseReactController.Create.response';
import { Request } from '../../../../TypeScript/BankruptcyCaseReactController.Create.request';
import { loadPostAPICall, postAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyCaseAPI } from './constants';
import { BankruptcyCaseReactModel } from '../../../../TypeScript/BankruptcyCaseReactModel';
import { IBankruptcyCase, IBankruptcyCreateCaseFormData } from '../../../../pages/Bankruptcy/CaseDetails/interfaces';
import { APIToCase, formDataToAPICreateRequest } from './transforms/transforms';

export const createCase = async (
    data: IBankruptcyCreateCaseFormData,
): Promise<IBankruptcyCase> => {
    const request: Request = formDataToAPICreateRequest(data);
    try {
        const response = await loadPostAPICall(BankruptcyCaseAPI.Create, request);
        const dataResponse: ReactResponseModel<BankruptcyCaseReactModel> =
            response.data;
        return  APIToCase(dataResponse.Item as BankruptcyCaseReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
