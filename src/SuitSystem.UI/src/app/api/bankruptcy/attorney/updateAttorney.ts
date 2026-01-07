import { ReactResponseModel } from '../../../../TypeScript/BankruptcyAttorneysReactController.Update.response';
import { Request } from '../../../../TypeScript/BankruptcyAttorneysReactController.Update.request';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyAttorneyReactModel } from '../../../../TypeScript/BankruptcyAttorneyReactModel';
import { APIToAttorney, formDataToAPIUpdate } from './transform';
import { BankruptcyAttorneyAPI } from './constants';
import { IBankruptcyAttorney, IBankruptcyAttorneyFormData } from '../../../../pages/Bankruptcy/Attorney/interfaces';

export const updateAttorney = async (
    data: IBankruptcyAttorneyFormData,
    bankruptcyCaseId: string
): Promise<IBankruptcyAttorney> => {
    const request: Request = formDataToAPIUpdate(data, bankruptcyCaseId);
    try {
        const response = await putAPI(
            BankruptcyAttorneyAPI.Update,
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
