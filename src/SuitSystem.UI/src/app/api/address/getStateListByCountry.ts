import Debug from 'debug';
import { ListModel } from '../../../TypeScript/ListsController.GetStateListForCountry.response';
import { convertListItemToListOption } from '../../../components/Form/utils';
import { IListOption } from '../../interfaces/IListOption';
import { getAPI } from '../configuration/axiosMethodCalls';

const log = Debug('api:address::getStateListByCountry');

/**
 * Fetch State List by Country
 * @returns IListOption[]
 */
export const getStateListByCountry = async (
    countyId: string
): Promise<IListOption[]> => {
    try {
        const response = await getAPI(
            `Lists/GetStateListForCountry/${countyId}`,
        );

        const resposeData: ListModel = response.data;
        const list = convertListItemToListOption(resposeData.Values);
        log('response: ', list);
        return list;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
