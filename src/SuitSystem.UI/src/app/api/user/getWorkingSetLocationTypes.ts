import { ListModel } from '../../../TypeScript/ListsController.GetSettingLocationTypes.response';
import { getAPI } from '../configuration/axiosMethodCalls';

/**
 * Get GetSettingLocationTypes
 * @returns Values[]
 * NOTE: Location list is hard coded in the C# land. There is no database call.
 * Consider using a hard-coded list in the front end.
 */
export const getSettingLocationTypes = async (): Promise<ListModel> => {
    try {
        const response = await getAPI(`Lists/GetSettingLocationTypes`);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
