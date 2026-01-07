
import { Request } from '../../../../TypeScript/CommonClaimsAgentsReactController.PrintLabels.request';
import { RouteInfo } from '../../../../TypeScript/CommonClaimsAgentsReactController.PrintLabels.response';
import { downloadAPI } from '../../configuration/axiosMethodCalls';
import { download } from '../../configuration/download';
import { ClaimAgentsAPI } from './constants';

export const downloadPrintLabels = async (
    data: Request
): Promise<RouteInfo> => {
    try {
        const response = await downloadAPI(ClaimAgentsAPI.DownloadLabel, data);
        const responseData: RouteInfo = response.data;

        download(response);
        return responseData;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
