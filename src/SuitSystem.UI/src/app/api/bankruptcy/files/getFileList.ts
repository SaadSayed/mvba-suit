import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyFilesReactController.List.response';

import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyFilesAPI } from './constants';
import { FileReactModel } from '../../../../TypeScript/FileReactModel';
import { APIToFile } from './transforms';
import { IBankruptcyFile } from '../../../../pages/Bankruptcy/File/interfaces';

export const getFileList = async (bankruptcyId: string): Promise<IBankruptcyFile[]> => {
    try {
        const responses = await getAPI(`${BankruptcyFilesAPI.List}${bankruptcyId}`);
        const dataResponse: ReactResponseListModel<FileReactModel>  =
            responses.data;

        return dataResponse.Items.map(APIToFile);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
