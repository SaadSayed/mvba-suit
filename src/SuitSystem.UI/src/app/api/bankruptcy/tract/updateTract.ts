import { IBankruptcyTract, IBankruptcyTractFormData } from '../../../../pages/Bankruptcy/Tract/interfaces';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyTractsReactController.Update.response';
import { BankruptcyTractReactModel } from '../../../../TypeScript/BankruptcyTractReactModel';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyTractAPI } from './constants';
import { APIToTract, formDataToAPIUpdateRequest } from './transforms';

export const updateTract = async (
    data: IBankruptcyTractFormData,
    tractId: string,
): Promise<IBankruptcyTract> => {
    const request = formDataToAPIUpdateRequest(data, tractId);
    try {
        const response = await putAPI(BankruptcyTractAPI.Update, request);
        const dataResponse: ReactResponseModel<BankruptcyTractReactModel> =
            response.data;
        return  APIToTract(dataResponse.Item as BankruptcyTractReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
