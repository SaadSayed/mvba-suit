import { ReactResponseListModel } from '../../../TypeScript/JurisdictionsReactController.List.response';
import { getAPI } from '../configuration/axiosMethodCalls';
import { JurisdictionAPI } from './constants';
import { JurisdictionReactModel } from '../../../TypeScript/JurisdictionReactModel';
import { IJurisdiction } from '../../../pages/Jurisdiction/interfaces';
import { APIToJurisdiction } from '../bankruptcy/claimant/transforms';

export const getJurisdictionsList = async (): Promise<IJurisdiction[]> => {
    
    try {
        const response = await getAPI(JurisdictionAPI.List);
        const responseData:  ReactResponseListModel<JurisdictionReactModel>   = response.data;
        return responseData.Items.map(APIToJurisdiction);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
