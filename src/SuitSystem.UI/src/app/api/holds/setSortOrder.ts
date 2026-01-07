import { postAPI } from "../configuration/axiosMethodCalls";
import { Request } from "../../../TypeScript/HoldsController.NormalizePriorities.request";
import { Alert } from "../../../TypeScript/HoldsController.NormalizePriorities.response";

export const setSortOrder = async ({
    idList,
}: {
    idList: string[],
}): Promise<Alert> => { 
    const request: Request = {
        SortOrder: idList
    }
    try {
        const response = await postAPI('/Holds/NormalizePriorities', request);
        return response.data;
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
