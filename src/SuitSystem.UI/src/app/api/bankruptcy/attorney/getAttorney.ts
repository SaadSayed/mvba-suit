import { ReactResponseModel } from '../../../../TypeScript/BankruptcyAttorneysReactController.Get.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyAttorneyAPI } from './constants'
import { APIToAttorney } from './transform';
import { BankruptcyAttorneyReactModel } from '../../../../TypeScript/BankruptcyAttorneyReactModel';
import { IBankruptcyAttorney } from '../../../../pages/Bankruptcy/Attorney/interfaces';

export const getAttorney = async (
    id: string,
): Promise<IBankruptcyAttorney> => {
    try {
        const response = await getAPI(`${BankruptcyAttorneyAPI.Get}${id}`);
        const dataResponse: ReactResponseModel<BankruptcyAttorneyReactModel> =
            response.data;
        return  APIToAttorney(dataResponse.Item as BankruptcyAttorneyReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
