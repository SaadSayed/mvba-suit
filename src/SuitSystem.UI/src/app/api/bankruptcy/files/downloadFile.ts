import { Request } from '../../../../TypeScript/BankruptcyFilesReactController.DownloadFile.request';
import { downloadAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyFilesAPI } from './constants';
import { download } from '../../configuration/download';
import Debug from 'debug';
const log = Debug('api:downloadFile');

export const downLoadFile = async ({
    apiKey,
    bankruptcyId,
}: {
    apiKey: string,
    bankruptcyId: string
}): Promise<any> => {
    const request: Request = {
        Key: apiKey,
        BankruptcyCaseId: bankruptcyId
    };
    log('downLoadFile', request);

    try {
        const response = await downloadAPI(
            BankruptcyFilesAPI.Download,
            request
        );
        log('downLoadFile response', response);
        download(response);
        return response.data;
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
