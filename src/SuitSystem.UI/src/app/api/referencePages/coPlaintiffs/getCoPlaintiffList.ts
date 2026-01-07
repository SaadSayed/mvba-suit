import { ReactResponseListModel } from '../../../../TypeScript/CoPlaintiffsController.List.response';
import { CommonCoPlaintiffListItemModel } from '../../../../TypeScript/CommonCoPlaintiffListItemModel';
import { ICoPlaintiffListItem } from '../../../interfaces/ICoPlaintiff';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { transformCoPlaintiffModelArraytoCoPlaintiffArray } from './utils';
import { checkResponseListModel } from '../../utils';
import { CoPlaintiffsAPI } from './constants';

export const getCoPlaintiffList = async (): Promise<ICoPlaintiffListItem[]> => {
    
    try {
        const response = await getAPI(CoPlaintiffsAPI.List);
        const dataResponse = response.data as ReactResponseListModel<CommonCoPlaintiffListItemModel>;
        checkResponseListModel(dataResponse);
        return transformCoPlaintiffModelArraytoCoPlaintiffArray(
            dataResponse.Items
        );

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
