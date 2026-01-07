import { ReactResponseModel } from '../../../../TypeScript/BankruptcyFilesReactController.Update.response';
import { Request } from '../../../../TypeScript/BankruptcyFilesReactController.Update.request';
import { getAPI, postAPI, putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyFilesAPI } from './constants';
import { FileReactModel } from '../../../../TypeScript/FileReactModel';
import { APIToFile } from './transforms';
import {
    IBankruptcyFile,
    IBankruptcyFileFormData
} from '../../../../pages/Bankruptcy/File/interfaces';

export const updateFile = async ({
    data,
    bankruptcyId,
    id
}: {
    data: IBankruptcyFileFormData;
    bankruptcyId: string;
    id: string;
}): Promise<IBankruptcyFile> => {
    const request: Request = {
        FileDescription: data.FileDescription,
        FileTypeId: data.FileType,
        IsStamped: data.IsStamped,
        Key: id,
        BankruptcyCaseId: bankruptcyId
    };

    try {
        const responses = await postAPI(BankruptcyFilesAPI.Update, request);
        const dataResponse: ReactResponseModel<FileReactModel> = responses.data;

        return APIToFile(dataResponse.Item as FileReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
