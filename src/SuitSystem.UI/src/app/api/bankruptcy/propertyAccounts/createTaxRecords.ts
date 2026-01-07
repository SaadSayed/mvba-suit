import {
    IBankruptcyPropertyAccount,
    IBankruptcyPropertyAccountWithTaxTableFormData
} from '../../../../pages/Bankruptcy/PropertyAccount/interfaces';
import { BankruptcyPropertyAccountReactModel } from '../../../../TypeScript/BankruptcyPropertyAccountReactModel';
import { Request } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.CreateTaxRecords.request';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.CreateEstimatedTaxRecords.response';
import { postAPI, putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyPropertyAccountAPI } from './constants';
import { APIToPropertyAccount } from './transforms';
import { RequestAddTaxRecordModel } from '../../../../TypeScript/RequestAddTaxRecordModel';

function createTaxRecordsRequest(
    data: IBankruptcyPropertyAccountWithTaxTableFormData
): RequestAddTaxRecordModel[] {
    if (!data || !data.NewTaxRecords || !Array.isArray(data.NewTaxRecords)) {
        console.error('Invalid data format for NewTaxRecords:', data);
        return [];
    }

    return data.NewTaxRecords.map((record) => {
        if (record.BaseTax) {
            return {
                ...record,
                TaxYear: data.NewTaxYear
            };
        }
    }).filter((record) => record !== undefined);
}

export const createTaxRecords = async (
    data: IBankruptcyPropertyAccountWithTaxTableFormData,
    propertyAccountId: string
): Promise<any> => {
    const newRecordsRequest = createTaxRecordsRequest(data);
    const request: Request = {
        TaxRecords: newRecordsRequest,
        PropertyAccountId: propertyAccountId
    };

    try {
        const response = await postAPI(
            BankruptcyPropertyAccountAPI.CreateTaxRecords,
            request
        );
        const dataResponse: ReactResponseModel<BankruptcyPropertyAccountReactModel> =
            response.data;
        return APIToPropertyAccount(
            dataResponse.Item as BankruptcyPropertyAccountReactModel
        );
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
