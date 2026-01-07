import {
    IBankruptcyPropertyAccount,
    IBankruptcyPropertyAccountFormData,
    IBankruptcyPropertyAccountWithTaxTableFormData
} from '../../../../pages/Bankruptcy/PropertyAccount/interfaces';
import { BankruptcyPropertyAccountReactModel } from '../../../../TypeScript/BankruptcyPropertyAccountReactModel';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.Update.response';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyPropertyAccountAPI } from './constants';
import { createTaxRecords } from './createTaxRecords';

import { APIToPropertyAccount, formDataToAPIUpdateRequest } from './transforms';
import { updateTaxRecords } from './updateTaxRecords';

export const updateAccountInfo = async (
    data: IBankruptcyPropertyAccountFormData,
    id: string
): Promise<IBankruptcyPropertyAccount> => {
    const request = formDataToAPIUpdateRequest(data, id);
    const response = await putAPI(BankruptcyPropertyAccountAPI.Update, request);

    const dataResponse: ReactResponseModel<BankruptcyPropertyAccountReactModel> =
        response.data;
    return APIToPropertyAccount(
        dataResponse.Item as BankruptcyPropertyAccountReactModel
    );
};

export const updateAccountTaxRecords = async (
    data: IBankruptcyPropertyAccountWithTaxTableFormData,
    propertyAccountId: string
): Promise<IBankruptcyPropertyAccount | void> => {

    try {
        // Update Both Account Info and Tax Records
        if (data.NewTaxYear && data.NewTaxYear.length > 0 && data.NewTaxRecords && data.NewTaxRecords.length > 0 && data.TaxRecords.length > 0) {
            // update new tax recrods
            const [ newTaxRecords, updatedTaxRecords ] = await Promise.all([    
                createTaxRecords(
                    data as IBankruptcyPropertyAccountWithTaxTableFormData,
                    propertyAccountId
                ),
                updateTaxRecords(data)
            ]);
            return await updateAccountInfo(data, propertyAccountId);
        }
        else if (data.NewTaxYear && data.NewTaxYear.length > 0 && data.NewTaxRecords && data.NewTaxRecords.length > 0) {
            // update new tax recrods
             await createTaxRecords(
                data as IBankruptcyPropertyAccountWithTaxTableFormData,
                propertyAccountId
            );
            return await updateAccountInfo(data, propertyAccountId);
        } 
        else if (data.TaxRecords.length > 0) {
            await updateTaxRecords(data);
            return await updateAccountInfo(data, propertyAccountId);
        } else {
            return await updateAccountInfo(data, propertyAccountId);
        }

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
