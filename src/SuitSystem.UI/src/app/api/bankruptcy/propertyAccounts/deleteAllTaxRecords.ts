import { Alert } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.DeleteAllTaxRecords.response';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyPropertyAccountAPI } from './constants';

export const deleteAllTaxRecords = async (propertyAccontId: string): Promise<Alert| void> => {
    try {
        const response = await postAPI(
            `${BankruptcyPropertyAccountAPI.DeleteAllTaxRecords}${propertyAccontId}`,
            {}
        );
        const dataResponse: Alert = response.data;
        return dataResponse;
    } catch (error: any) {
        console.error('Error deleting tax record:', error);

    }
};
