import { ReactResponseModel } from '../../../../TypeScript/BankruptcyCaseReactController.Update.response';
import { Request } from '../../../../TypeScript/BankruptcyCaseReactController.Update.request';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyCaseAPI } from './constants';
import { BankruptcyCaseReactModel } from '../../../../TypeScript/BankruptcyCaseReactModel';
import { IBankruptcyCase, IBankruptcyCaseFormData } from '../../../../pages/Bankruptcy/CaseDetails/interfaces';
import { APIToCase, formDataToAPIUpdateRequest } from './transforms/transforms';

export const updateCase = async (
    data: IBankruptcyCaseFormData,
    id: string,
): Promise<IBankruptcyCase> => {
    const request: Request = formDataToAPIUpdateRequest(data, id);
    try {
        const response = await putAPI(BankruptcyCaseAPI.Update, request);
        const dataResponse: ReactResponseModel<BankruptcyCaseReactModel> =
            response.data;
        return  APIToCase(dataResponse.Item as BankruptcyCaseReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
