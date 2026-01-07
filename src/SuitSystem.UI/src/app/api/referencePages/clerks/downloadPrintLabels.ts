import Debug from 'debug';
import { Request } from '../../../../TypeScript/ClerksController.PrintLabels.request';
import { RouteInfo } from '../../../../TypeScript/ClerksController.PrintLabels.response';

import { downloadAPI } from '../../configuration/axiosMethodCalls';
import { download } from '../../configuration/download';
import { CLERK_LOG, ClerksAPI } from './constants';
const log = Debug(`${CLERK_LOG}downloadPrintLabels`);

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
        const response = await downloadAPI(ClerksAPI.DownloadLabels, data);
        const responseData: RouteInfo = response.data;

        download(response);
        return responseData;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
