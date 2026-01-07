
import { Request } from '../../../../TypeScript/CommonBankruptcyAttorneysController.PrintLabels.request';
import { RouteInfo } from '../../../../TypeScript/CommonBankruptcyAttorneysController.PrintLabels.response';
import { downloadAPI } from '../../configuration/axiosMethodCalls';
import { download } from '../../configuration/download';
import { CommonBankruptcyAttorneyAPI } from './constants';

export const downloadPrintLabels = async (
    data: Request
): Promise<RouteInfo> => {
    try {
        const response = await downloadAPI(CommonBankruptcyAttorneyAPI.DownloadLabel, data);
        const responseData: RouteInfo = response.data;

        download(response);
        return responseData;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
