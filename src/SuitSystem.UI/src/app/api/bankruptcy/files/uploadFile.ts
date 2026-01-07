import { ReactResponseModel } from '../../../../TypeScript/BankruptcyFilesReactController.UploadFile.response';
import { uploadAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyFilesAPI } from './constants';
import { FileReactModel } from '../../../../TypeScript/FileReactModel';
import { APIToFile } from './transforms';
import { IBankruptcyFile, IBankruptcyFileUploadFormData } from '../../../../pages/Bankruptcy/File/interfaces';

export const uploadFile = async (
    data: IBankruptcyFileUploadFormData,
    bankruptcyId: string
): Promise<IBankruptcyFile> => {
 // https://github.com/mvbalaw/mvba-suit/issues/749#issuecomment-2932102551
    const formData = new FormData();
    formData.append('FileDescription', data.FileDescription);
    formData.append('FileTypeId', data.FileType);
    formData.append('BankruptcyCaseId', bankruptcyId);
    formData.append('IsStamped', data.IsStamped.toString());
    formData.append('Files', data.File[0]);

    try {
        const response = await uploadAPI(BankruptcyFilesAPI.Upload, formData);
        const dataResponse: ReactResponseModel<FileReactModel>  = response.data;
       
        return APIToFile(dataResponse.Item as FileReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
