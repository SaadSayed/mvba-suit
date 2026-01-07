import { postAPI } from '../../configuration/axiosMethodCalls';
import { CommonBankruptcyAttorneyAPI } from './constants';
import { ReactResponseModel } from '../../../../TypeScript/CommonBankruptcyAttorneysController.Create.response';
import { Request } from '../../../../TypeScript/CommonBankruptcyAttorneysController.Create.request';
import { APIToBankruptcyAttorney } from './transforms/APIToBankruptcyAttorney';
import { CommonBankruptcyAttorneyModel } from '../../../../TypeScript/CommonBankruptcyAttorneyModel';
import { ICommonBankruptcyAttorneyFormData } from '../../../../pages/reference/CommonBankruptcyAttorneys/Edit/interfaces';
import { formDataToAPICreate } from './transforms/formDataToAPICreate';

export const createAttorney = async (data: ICommonBankruptcyAttorneyFormData) => {
    const request: Request = formDataToAPICreate(data);
    try {
        const response = await postAPI(CommonBankruptcyAttorneyAPI.Create, request);
        const dataResponse: ReactResponseModel<CommonBankruptcyAttorneyModel> =
            response.data;
        return  APIToBankruptcyAttorney(dataResponse.Item)
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
