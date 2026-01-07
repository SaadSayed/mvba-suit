import { IBankruptcyPropertyAccount, IBankruptcyPropertyAccountWithTaxTableFormData } from '../../../../pages/Bankruptcy/PropertyAccount/interfaces';
import { BankruptcyPropertyAccountReactModel } from '../../../../TypeScript/BankruptcyPropertyAccountReactModel';
import { Request } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.UpdateTaxRecords.request';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.Update.response';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyPropertyAccountAPI } from './constants';
import { APIToPropertyAccount } from './transforms';
import { RequestUpdateTaxRecordModel } from '../../../../TypeScript/RequestUpdateTaxRecordModel';

export const updateTaxRecords = async (
    data: IBankruptcyPropertyAccountWithTaxTableFormData,
): Promise<IBankruptcyPropertyAccount> => {
    try {
        // TODO: https://github.com/mvbalaw/mvba-suit/issues/584
        const request: Request = {
            TaxRecords: data.TaxRecords.filter(element => element.Id.length > 0) as RequestUpdateTaxRecordModel[]
        };

        const response = await putAPI(
            BankruptcyPropertyAccountAPI.UpdateTaxRecords,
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
