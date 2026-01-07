import { getAPI } from '../../configuration/axiosMethodCalls';
import { CommonBankruptcyAttorneyAPI } from './constants';
import { ReactResponseModel } from '../../../../TypeScript/CommonBankruptcyAttorneysController.Get.response';
import { APIToBankruptcyAttorney } from './transforms/APIToBankruptcyAttorney';
import { ICommonBankruptcyAttorney } from '../../../../pages/reference/CommonBankruptcyAttorneys/interface';
import { CommonBankruptcyAttorneyModel } from '../../../../TypeScript/CommonBankruptcyAttorneyModel';

export const getAttorney = async (
    id: string,
): Promise<ICommonBankruptcyAttorney> => {
    try {
        const response = await getAPI(`${CommonBankruptcyAttorneyAPI.Get}${id}`);
        const dataResponse: ReactResponseModel<CommonBankruptcyAttorneyModel> =
            response.data;
        return  APIToBankruptcyAttorney(dataResponse.Item)
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
