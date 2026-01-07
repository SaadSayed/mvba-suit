import Debug from 'debug';
import { Request } from '../../../../TypeScript/CoPlaintiffsController.PrintLabels.request';
import { RouteInfo } from '../../../../TypeScript/CoPlaintiffsController.PrintLabels.response';
import { downloadAPI } from '../../configuration/axiosMethodCalls';
import { download } from '../../configuration/download';
import { CoPlaintiffsAPI } from './constants';
const log = Debug('api:coPlaintiffs:downloadCoPlaintiffPrintLabels');

/**
 * Download mutlpiple labels
 * @param data Request
 * @returns
 */
export const downloadPrintLabels = async (
    data: Request
): Promise<RouteInfo> => {
    log('data: ', data);
    try {
        const response = await downloadAPI(CoPlaintiffsAPI.DownloadLabels, data);
        download(response);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
