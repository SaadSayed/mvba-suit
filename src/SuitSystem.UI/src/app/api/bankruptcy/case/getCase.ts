import { ReactResponseModel } from '../../../../TypeScript/BankruptcyCaseReactController.Get.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyCaseAPI } from './constants';
import { BankruptcyCaseReactModel } from '../../../../TypeScript/BankruptcyCaseReactModel';
import { IBankruptcyCase } from '../../../../pages/Bankruptcy/CaseDetails/interfaces';
import { APIToCase } from './transforms/transforms';

export const getCase = async (
    id: string,
): Promise<IBankruptcyCase> => {
    try {
        const response = await getAPI(`${BankruptcyCaseAPI.Get}${id}`);
        const dataResponse: ReactResponseModel<BankruptcyCaseReactModel> =
            response.data;
        return  APIToCase(dataResponse.Item as BankruptcyCaseReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
