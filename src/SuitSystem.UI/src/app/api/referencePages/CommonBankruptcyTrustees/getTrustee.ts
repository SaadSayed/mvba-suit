import { getAPI } from '../../configuration/axiosMethodCalls';
import { ReactResponseModel } from '../../../../TypeScript/CommonBankruptcyAttorneysController.Get.response';
import { CommonBankruptcyAttorneyModel } from '../../../../TypeScript/CommonBankruptcyAttorneyModel';
import { ICommonBankruptcyTrustee } from '../../../../pages/reference/CommonBankruptcyTrustees/interfaces';
import { APIToBankruptcyTrustee } from './transform/APIToBankruptcyTrustee';
import { CommonBankruptcyTrusteesAPI } from './constants';

export const getTrustee = async (
    id: string,
): Promise<ICommonBankruptcyTrustee> => {
    try {
        const response = await getAPI(`${CommonBankruptcyTrusteesAPI.Get}${id}`);
        const dataResponse: ReactResponseModel<CommonBankruptcyAttorneyModel> =
            response.data;
        return  APIToBankruptcyTrustee(dataResponse.Item)
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
