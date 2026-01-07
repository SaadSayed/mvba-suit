import Debug from 'debug';
import { RouteInfo } from '../../../../TypeScript/NewspapersController.PrintLabels.response';
import { Request } from '../../../../TypeScript/NewspapersController.PrintLabels.request';
import { downloadAPI } from '../../configuration/axiosMethodCalls';
import { download } from '../../configuration/download';
import { NewspapersAPI } from './constants';

const log = Debug('api:newspaper:downloadPrintLabels');

/**
 * Download mutlpiple labels
 */
export const downloadPrintLabels = async (
    data: Request
): Promise<RouteInfo> => {
    log('data: ', data);
    try {
        const response = await downloadAPI(
            NewspapersAPI.DownloadLabel,
            data
        );
        download(response);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
