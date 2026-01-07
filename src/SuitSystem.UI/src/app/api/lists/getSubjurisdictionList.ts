import { ReactResponseListModel } from '../../../TypeScript/ListsController.GetSubjurisdictionsForJurisdiction.response';
import { getAPI } from '../configuration/axiosMethodCalls';
import { ListAPI } from './constants';
import { ReactSubjurisdictionListModel } from '../../../TypeScript/ReactSubjurisdictionListModel';

export interface ISubjurisdiction {
    id: string;
    displayName: string;
    displayOrderNumber: number;
    isSelectForProcessing: boolean;
    active: boolean;
    isClient: boolean;
    subjurisdictionCode: string;
}

export function transform(api: ReactSubjurisdictionListModel): ISubjurisdiction {
    return {
        id: api.Id,
        displayName: api.DisplayName,
        displayOrderNumber: api.DisplayOrderNumber,
        isSelectForProcessing: api.IsSelectForProcessing,
        active: api.Active,
        isClient: api.IsClient,
        subjurisdictionCode: api.SubjurisdictionCode
    };
}

export const getSubjurisdictionList = async (jurisdictionId: string): Promise<ISubjurisdiction[]> => {
    try {
        const response = await getAPI(`${ListAPI.getSubjurisdictionsForJurisdiction}/${jurisdictionId}`);
        const responseData:  ReactResponseListModel<ReactSubjurisdictionListModel>  = response.data;
        const list: ReactSubjurisdictionListModel[] = responseData.Items;
        return list.map(transform);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
