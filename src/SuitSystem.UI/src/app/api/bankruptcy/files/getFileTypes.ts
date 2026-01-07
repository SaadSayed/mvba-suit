import {ReactResponseListModel } from '../../../../TypeScript/ListsController.GetBankruptcyFileTypes.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyFilesAPI } from './constants';
import { IListOption } from '../../../interfaces/IListOption';
import { KeyAndDescriptionReactModel } from '../../../../TypeScript/KeyAndDescriptionReactModel';
import { APIKeyAndDescriptionToListOption } from '../../../utilities/listOption/APIKeyAndDescriptionToListOption';

export const getFileTypes = async (): Promise<IListOption[]> => {
    try {
        const responses = await getAPI(BankruptcyFilesAPI.FileTypeList);
        const dataResponse: ReactResponseListModel<KeyAndDescriptionReactModel>  =
            responses.data;

        return dataResponse.Items.map(APIKeyAndDescriptionToListOption)
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
