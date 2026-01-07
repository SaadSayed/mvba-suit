import { IBankruptcyPropertyAccount } from '../../../../pages/Bankruptcy/PropertyAccount/interfaces';
import { BankruptcyPropertyAccountReactModel } from '../../../../TypeScript/BankruptcyPropertyAccountReactModel';
import { Request } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.CreateEstimatedTaxRecords.request';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.CreateEstimatedTaxRecords.response';
import { postAPI, putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyPropertyAccountAPI } from './constants';
import { APIToPropertyAccount } from './transforms';

export const createEstimatedTaxRecords = async (
    propertyAccountId: string,
    taxYear: string,
): Promise<IBankruptcyPropertyAccount> => {
    try {
      
        const request: Request = {
            PropertyAccountId: propertyAccountId,
            TaxYear: taxYear,
        };

        const response = await postAPI(
            BankruptcyPropertyAccountAPI.CreateEstimatedTaxRecords,
            request
        );
        const dataResponse:  ReactResponseModel<BankruptcyPropertyAccountReactModel>  =
            response.data;
        return APIToPropertyAccount(
            dataResponse.Item as BankruptcyPropertyAccountReactModel
        );
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
