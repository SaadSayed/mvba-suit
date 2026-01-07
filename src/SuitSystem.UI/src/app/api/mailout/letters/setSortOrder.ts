import { Request } from '../../../../TypeScript/LetterTemplatesController.NormalizeDisplayOrderNumbers.request';
import { Alert } from '../../../../TypeScript/LetterTemplatesController.NormalizeDisplayOrderNumbers.response';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { LetterTemplatesAPI } from './constants';

export const setSortOrder = async ({
    idList,
}: {
    idList: string[],
}): Promise<Alert> => { 

    const request: Request = {
        SortOrder: idList
    }
    try {
        const respnose = await postAPI(LetterTemplatesAPI.SetSortOrder, request);
        return respnose.data;
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
