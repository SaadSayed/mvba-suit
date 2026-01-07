import { ReactResponseListModel } from '../../../TypeScript/ListsController.GetSubjurisdictionsForJurisdiction.response';
import { getAPI } from '../configuration/axiosMethodCalls';
import { ListAPI } from './constants';
import { ReactSubjurisdictionListModel } from '../../../TypeScript/ReactSubjurisdictionListModel';

export const getSubjurisdictionsForJurisdiction = async (jurisdictionId: string): Promise<ReactSubjurisdictionListModel[]> => {
    try {
        const response = await getAPI(`${ListAPI.getSubjurisdictionsForJurisdiction}/${jurisdictionId}`);
        const responseData:  ReactResponseListModel<ReactSubjurisdictionListModel>  = response.data;
        const list: ReactSubjurisdictionListModel[] = responseData.Items;
        return list;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
