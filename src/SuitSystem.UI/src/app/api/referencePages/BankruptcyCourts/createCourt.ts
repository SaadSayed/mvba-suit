import { IBankruptcyCourt } from '../../../../pages/reference/BankruptcyCourt/interfaces';
import { BankruptcyCourtModel } from '../../../../TypeScript/BankruptcyCourtModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyCourtsController.Create.response';
import { Request } from '../../../../TypeScript/BankruptcyCourtsController.Create.request';
import {  postAPI, putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyCourtsAPI } from './constants';
import { APIToBankruptcyCourt } from './transforms/APIToBankruptcyCourt';
import { IBankruptcyCourtFormData } from '../../../../pages/reference/BankruptcyCourt/Edit/interfaces';
import { formToAPICreate } from './transforms/formToAPIRequest';

export const createCourt = async (
    data: IBankruptcyCourtFormData,
): Promise<IBankruptcyCourt> => {
    const request: Request = formToAPICreate(data);

    try {
        const response = await putAPI(BankruptcyCourtsAPI.Create, request);
        const dataResponse: ReactResponseModel<BankruptcyCourtModel> =
            response.data;
        return  APIToBankruptcyCourt(dataResponse.Item as BankruptcyCourtModel)
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
