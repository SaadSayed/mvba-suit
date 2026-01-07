import { Request } from '../../../../TypeScript/BankruptcySearchReactController.GenerateSelectedCasesSearchCsvFile.request';
import { downloadAPI, loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { BankruptcySearchAPI } from './constants';
import { download } from '../../configuration/download';

export const downloadCSV = async (
    ids: string[]
): Promise<void> => {
    const request: Request = {
        Cases: ids
    };
    try {
        const response = await downloadAPI(
            BankruptcySearchAPI.DownloadCSV,
            request
        );
        return response.data
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
