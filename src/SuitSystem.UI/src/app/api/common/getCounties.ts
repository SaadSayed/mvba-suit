import { ListModel } from '../../../TypeScript/ListsController.GetCounties.response';
import { getAPI } from '../configuration/axiosMethodCalls';

/**
 * Get Counties that have Courts. 
 * @returns Values[]
 * NOTE: Court list is a hard coded list in C# land. There is no database call. 
 * It might be more efficient to just use a hard-coded list in the front end.
 */
export const getCounties = async (): Promise<ListModel> => {
    try {
        const response = await getAPI(`Lists/GetCounties`);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
