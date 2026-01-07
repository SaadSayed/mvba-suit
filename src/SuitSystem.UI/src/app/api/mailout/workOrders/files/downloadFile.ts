import { downloadAPI } from "../../../configuration/axiosMethodCalls";
import { download } from "../../../configuration/download";
import { Request } from "../../../../../TypeScript/WorkOrderFilesReactController.DownloadFile.request"
import Debug from "debug";

const log = Debug('api:mailout:workOrders:files:downloadFile');
export const downloadFile = async ({
    fileId,
    workOrderId
}: {
    fileId: string;
    workOrderId: string;
}) => {
    const request: Request = {
        FileId: fileId,
        WorkOrderNumber: workOrderId
    };
    log('Downloading file with ID:', fileId);
    log('Downloading file with Work Order ID:', workOrderId);
    try {
        const response = await downloadAPI(
            `WorkOrderFilesReact/DownloadFile`,
            request
        );
        download(response);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};