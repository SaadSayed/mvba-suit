import { putAPI } from '../../configuration/axiosMethodCalls';
import { CommonBankruptcyAttorneyAPI } from './constants';
import { ReactResponseModel } from '../../../../TypeScript/CommonBankruptcyAttorneysController.Update.response';
import { Request } from '../../../../TypeScript/CommonBankruptcyAttorneysController.Update.request';
import { APIToBankruptcyAttorney } from './transforms/APIToBankruptcyAttorney';
import { CommonBankruptcyAttorneyModel } from '../../../../TypeScript/CommonBankruptcyAttorneyModel';
import { ICommonBankruptcyAttorneyFormData } from '../../../../pages/reference/CommonBankruptcyAttorneys/Edit/interfaces';
import { formDataToAPIUpdate } from './transforms/formDataToAPIUpdate';

export const updateAttorney = async (data: ICommonBankruptcyAttorneyFormData, id: string) => {
    const request: Request = formDataToAPIUpdate(data, id);
    try {
        const response = await putAPI(CommonBankruptcyAttorneyAPI.Update, request);
        const dataResponse: ReactResponseModel<CommonBankruptcyAttorneyModel> =
            response.data;
        return  APIToBankruptcyAttorney(dataResponse.Item)
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
