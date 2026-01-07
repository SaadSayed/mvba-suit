import { downloadAPI } from "../../configuration/axiosMethodCalls";
import { download } from "../../configuration/download";

export const downloadCSV = async () => {
    try {
        const response = await downloadAPI(
            `MassMailDefaults/GenerateMassMailDefaultCsv`,
            {}
        );
        download(response);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};