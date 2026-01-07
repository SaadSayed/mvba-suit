import { Alert } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.DeleteTaxRecord.response';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyPropertyAccountAPI } from './constants';

export const deleteTaxRecord = async (taxRecordId: string): Promise<Alert| void> => {
    try {
        const response = await postAPI(
            `${BankruptcyPropertyAccountAPI.DeleteTaxRecord}${taxRecordId}`,
            {}
        );
        const dataResponse: Alert = response.data;
        return dataResponse;
    } catch (error: any) {
        console.error('Error deleting tax record:', error);

    }
};
