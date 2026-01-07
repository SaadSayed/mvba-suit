import { IBankruptcyTract } from '../../../../pages/Bankruptcy/Tract/interfaces';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyTractsReactController.Get.response';
import { BankruptcyTractReactModel } from '../../../../TypeScript/BankruptcyTractReactModel';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyTractAPI } from './constants';
import { APIToTract } from './transforms';

export const getTract = async (
    tractId: string,
): Promise<IBankruptcyTract> => {
    try {
        const response = await getAPI(`${BankruptcyTractAPI.Get}${tractId}`);
        const dataResponse: ReactResponseModel<BankruptcyTractReactModel> =
            response.data;
        return  APIToTract(dataResponse.Item as BankruptcyTractReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
