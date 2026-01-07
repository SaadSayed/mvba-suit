import { Request } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.DeleteTaxRecordsForTaxYear.request';
import { Alert } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.DeleteTaxRecordsForTaxYear.response';
import { deleteAPI, postAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyPropertyAccountAPI } from './constants';

export const deleteTaxRecordsByYear = async (propertyAccontId: string, year: string): Promise<Alert| void> => {
    const request: Request = {
        PropertyAccountId: propertyAccontId,
        TaxYear: year
    };
    try {
        const response = await postAPI(
            BankruptcyPropertyAccountAPI.DeleteTaxRecordsForTaxYear, request
        );
        const dataResponse: Alert = response.data;
        return dataResponse;
    } catch (error: any) {
        console.error('Error deleting tax record:', error);

    }
};
