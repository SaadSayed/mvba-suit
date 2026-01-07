import {
    IBankruptcyPropertyAccount,
    IBankruptcyPropertyAccountFormData
} from '../../../../pages/Bankruptcy/PropertyAccount/interfaces';
import { BankruptcyPropertyAccountReactModel } from '../../../../TypeScript/BankruptcyPropertyAccountReactModel';
import { Request } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.CalculateTaxes.request';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.CalculateTaxes.response';

import {
    getAPI,
    loadPostAPICall,
    postAPI,
    putAPI
} from '../../configuration/axiosMethodCalls';
import { BankruptcyPropertyAccountAPI } from './constants';
import { APIToPropertyAccount, formDataToAPICreateRequest } from './transforms';

export const calculateTaxes = async (
    data: any,
    propertyAccountId: string
): Promise<IBankruptcyPropertyAccount> => {
    try {
        const request: Request = {
            TaxCalculationMonth: data.TaxCalculationMonth,
            TaxCalculationYear: data.TaxCalculationYear,
            PropertyAccountId: propertyAccountId
        };

        const response = await postAPI(
            BankruptcyPropertyAccountAPI.CalculateTaxes,
            request
        );
        const dataResponse: ReactResponseModel<BankruptcyPropertyAccountReactModel>  =
            response.data;
        return APIToPropertyAccount(
            dataResponse.Item as BankruptcyPropertyAccountReactModel
        );
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
