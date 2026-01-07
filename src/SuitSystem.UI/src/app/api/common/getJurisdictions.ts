import { ReactResponseListModel } from '../../../TypeScript/ListsController.GetJurisdictions.response';
import { IListOption } from '../../interfaces/IListOption';
import { getAPI } from '../configuration/axiosMethodCalls';
import { KeyAndDescriptionReactModel } from '../../../TypeScript/KeyAndDescriptionReactModel';
import { APIKeyAndDescriptionToListOption } from '../../utilities/listOption/APIKeyAndDescriptionToListOption';

export const getJurisdictions = async (): Promise<IListOption[]> => {
    
    try {
        const response = await getAPI(`/Lists/GetJurisdictions`);
        const responseData:  ReactResponseListModel<KeyAndDescriptionReactModel>   = response.data;
        return responseData.Items.map(APIKeyAndDescriptionToListOption);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
