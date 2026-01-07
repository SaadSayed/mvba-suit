import { ReactResponseModel } from '../../../../TypeScript/BankruptcyCaseReactController.ShowTaxes.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyCaseAPI } from './constants';
import { APItoShowTaxes } from './transforms/showTaxes';
import { ICaseTax } from '../../../../pages/Bankruptcy/ShowTaxes/interfaces';
import { CaseTaxDisplayReactModel } from '../../../../TypeScript/CaseTaxDisplayReactModel';

export const showTaxes = async (
    id: string,
): Promise<ICaseTax> => {
    try {
        const response = await getAPI(`${BankruptcyCaseAPI.ShowTaxes}${id}`);
        const dataResponse: ReactResponseModel<CaseTaxDisplayReactModel> =
            response.data;
        return  APItoShowTaxes(dataResponse.Item as CaseTaxDisplayReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
