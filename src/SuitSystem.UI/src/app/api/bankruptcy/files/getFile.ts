import { ReactResponseModel } from '../../../../TypeScript/BankruptcyFilesReactController.Get.response';
import { Request } from '../../../../TypeScript/BankruptcyFilesReactController.Get.request';
import { getAPI, postAPI, putAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyFilesAPI } from './constants';
import { FileReactModel } from '../../../../TypeScript/FileReactModel';
import { APIToFile } from './transforms';
import { IBankruptcyFile } from '../../../../pages/Bankruptcy/File/interfaces';

export const getFile = async (id: string, bankruptcyCaseId: string): Promise<IBankruptcyFile> => {
    const request: Request = {
        Key: id,
        BankruptcyCaseId: bankruptcyCaseId
    };
    if (!id || !bankruptcyCaseId) {
        throw new Error('File ID and Bankruptcy Case Id is required to get a file.');
    }
    try {
        const responses = await postAPI(BankruptcyFilesAPI.Get, request);
        const dataResponse: ReactResponseModel<FileReactModel>  =
            responses.data;

        return APIToFile(dataResponse.Item as FileReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
