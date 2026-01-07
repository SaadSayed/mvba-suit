
import { Request } from '../../../../TypeScript/CommonBankruptcyTrusteesController.PrintLabels.request';
import { RouteInfo } from '../../../../TypeScript/CommonBankruptcyTrusteesController.PrintLabels.response';
import { downloadAPI } from '../../configuration/axiosMethodCalls';
import { download } from '../../configuration/download';
import { CommonBankruptcyTrusteesAPI } from './constants';

export const downloadPrintLabels = async (
    data: Request
): Promise<RouteInfo> => {
    try {
        const response = await downloadAPI(CommonBankruptcyTrusteesAPI.DownloadLabel, data);
        const responseData: RouteInfo = response.data;

        download(response);
        return responseData;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
