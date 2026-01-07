import { postAPI } from '../../configuration/axiosMethodCalls';
import { ReactResponseModel } from '../../../../TypeScript/CommonBankruptcyTrusteesController.Create.response';
import { Request } from '../../../../TypeScript/CommonBankruptcyTrusteesController.Create.request';
import { ICommonBankruptcyTrusteeFormData } from '../../../../pages/reference/CommonBankruptcyTrustees/Edit/interfaces';
import { APIToBankruptcyTrustee } from './transform/APIToBankruptcyTrustee';
import { formDataToAPICreate } from './transform/formDataToAPICreate';
import { CommonBankruptcyTrusteeModel } from '../../../../TypeScript/CommonBankruptcyTrusteeModel';
import { CommonBankruptcyTrusteesAPI } from './constants';

export const createTrustee = async (data: ICommonBankruptcyTrusteeFormData) => {
    const request: Request = formDataToAPICreate(data);
    try {
        const response = await postAPI(CommonBankruptcyTrusteesAPI.Create, request);
        const dataResponse: ReactResponseModel<CommonBankruptcyTrusteeModel> =
            response.data;
        return  APIToBankruptcyTrustee(dataResponse.Item)
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
