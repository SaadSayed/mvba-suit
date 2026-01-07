import { ListModel } from '../../../TypeScript/ListsController.GetSettingTypes.response';
import { getAPI } from '../configuration/axiosMethodCalls';

export const getWorkingSetSettingsTypes = async (): Promise<ListModel> => {
    try {
        const response = await getAPI(`Lists/GetCurrentUserSettings`);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
