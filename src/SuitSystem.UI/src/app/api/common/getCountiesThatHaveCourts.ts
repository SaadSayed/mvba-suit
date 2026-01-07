import Debug from 'debug';
import { ListModel } from '../../../TypeScript/ListsController.GetCountiesThatHaveCourts.response';
import { getAPI } from '../configuration/axiosMethodCalls';
const log = Debug('app:api:users:GetCountiesThatHaveCourts');

/**
 * Get Counties that have Courts. 
 * @returns Values[]
 * NOTE: Court list is a hard coded list in the C# land. There is no database call. 
 * It might be more efficient to jsut use a hard-coded list in the front end.
 */
export const getCountiesThatHaveCourts = async (): Promise<ListModel> => {
    try {
        const response = await getAPI(`Lists/GetCountiesThatHaveCourts`);
        log('response: ', response);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
