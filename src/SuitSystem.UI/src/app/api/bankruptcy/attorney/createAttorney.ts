import { ReactResponseModel } from '../../../../TypeScript/BankruptcyAttorneysReactController.Create.response';
import { Request } from '../../../../TypeScript/BankruptcyAttorneysReactController.Create.request';
import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { BankruptcyAttorneyReactModel } from '../../../../TypeScript/BankruptcyAttorneyReactModel';
import { APIToAttorney, formDataToAPICreate } from './transform';
import { BankruptcyAttorneyAPI } from './constants';
import { IBankruptcyAttorney, IBankruptcyAttorneyFormData } from '../../../../pages/Bankruptcy/Attorney/interfaces';

export const createAttorney = async (
    data: IBankruptcyAttorneyFormData,
    bankruptcyCaseId: string
): Promise<IBankruptcyAttorney> => {
    const request: Request = formDataToAPICreate(data, bankruptcyCaseId);
    try {
        const response = await loadPostAPICall(
            BankruptcyAttorneyAPI.Create,
            request
        );
        const dataResponse: ReactResponseModel<BankruptcyAttorneyReactModel> =
            response.data;
        return APIToAttorney(
            dataResponse.Item as BankruptcyAttorneyReactModel
        );
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
