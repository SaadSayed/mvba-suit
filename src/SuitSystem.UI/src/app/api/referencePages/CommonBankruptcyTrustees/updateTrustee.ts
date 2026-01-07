import { putAPI } from '../../configuration/axiosMethodCalls';
import { ReactResponseModel } from '../../../../TypeScript/CommonBankruptcyTrusteesController.Update.response';
import { Request } from '../../../../TypeScript/CommonBankruptcyTrusteesController.Update.request';
import { ICommonBankruptcyTrusteeFormData } from '../../../../pages/reference/CommonBankruptcyTrustees/Edit/interfaces';
import { APIToBankruptcyTrustee } from './transform/APIToBankruptcyTrustee';
import { formDataToAPIUpdate } from './transform/formDataToAPIUpdate';
import { CommonBankruptcyTrusteeModel } from '../../../../TypeScript/CommonBankruptcyTrusteeModel';
import { CommonBankruptcyTrusteesAPI } from './constants';

export const updateTrustee = async (data: ICommonBankruptcyTrusteeFormData, id: string) => {
    const request: Request = formDataToAPIUpdate(data, id);
    try {
        const response = await putAPI(CommonBankruptcyTrusteesAPI.Update, request);
        const dataResponse: ReactResponseModel<CommonBankruptcyTrusteeModel> =
            response.data;
        return  APIToBankruptcyTrustee(dataResponse.Item)
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
