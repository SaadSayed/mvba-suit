import { IBankruptcyCourt } from '../../../../pages/reference/BankruptcyCourt/interfaces';
import { BankruptcyCourtModel } from '../../../../TypeScript/BankruptcyCourtModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyCourtsController.Get.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyCourtsAPI } from './constants';
import { APIToBankruptcyCourt } from './transforms/APIToBankruptcyCourt';

export const getCourt = async (
    id: string,
): Promise<IBankruptcyCourt> => {
    try {
        const response = await getAPI(`${BankruptcyCourtsAPI.Get}${id}`);
        const dataResponse: ReactResponseModel<BankruptcyCourtModel> =
            response.data;
        return  APIToBankruptcyCourt(dataResponse.Item as BankruptcyCourtModel)
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
