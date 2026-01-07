import { IBankruptcyCourt } from '../../../../pages/reference/BankruptcyCourt/interfaces';
import { BankruptcyCourtModel } from '../../../../TypeScript/BankruptcyCourtModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyCourtsController.Update.response';
import { Request } from '../../../../TypeScript/BankruptcyCourtsController.Update.request';
import {  putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyCourtsAPI } from './constants';
import { APIToBankruptcyCourt } from './transforms/APIToBankruptcyCourt';
import { IBankruptcyCourtFormData } from '../../../../pages/reference/BankruptcyCourt/Edit/interfaces';
import { formToAPIUpdate } from './transforms/formToAPIRequest';

export const updateCourt = async (
    data: IBankruptcyCourtFormData,
    id: string
): Promise<IBankruptcyCourt> => {
    const request: Request = formToAPIUpdate(data, id);

    try {
        const response = await putAPI(BankruptcyCourtsAPI.Update, request);
        const dataResponse: ReactResponseModel<BankruptcyCourtModel> =
            response.data;
        return  APIToBankruptcyCourt(dataResponse.Item as BankruptcyCourtModel)
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
