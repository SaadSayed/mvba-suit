 import { Request } from '../../../../TypeScript/BankruptcyCaseReactController.UpdateTaxes.request';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyCaseReactController.UpdateTaxes.response';
import { getAPI, postAPI, putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyCaseAPI } from './constants';
import { APItoShowTaxes } from './transforms/showTaxes';
import { ICaseTax } from '../../../../pages/Bankruptcy/ShowTaxes/interfaces';
import { CaseTaxDisplayReactModel } from '../../../../TypeScript/CaseTaxDisplayReactModel';

export const updateTaxes = async ({
    bankruptcyCaseId,
    taxRecordIds
}: {
    bankruptcyCaseId: string;
    taxRecordIds: string[];
}): Promise<ICaseTax> => {

    const request: Request = {
        Id: bankruptcyCaseId,
        ItemIds: taxRecordIds
    };
    try {
        const response = await putAPI(BankruptcyCaseAPI.UpdateTaxes, request);
        const dataResponse: ReactResponseModel<CaseTaxDisplayReactModel> =
            response.data;
        return  APItoShowTaxes(dataResponse.Item as CaseTaxDisplayReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
