import Debug from 'debug';
import { Request } from '../../../../TypeScript/NewspapersController.Delete.request';
import { Alert } from '../../../../TypeScript/NewspapersController.Delete.response';
import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { NewspapersAPI } from './constants';
import { DeleteAPI } from '../../../stores/abstractStores/interfaces';
const log = Debug('components:dataLayer:methods:deleteMultiple');

/**
 * Delete newspaper
 */
export const deleteMultiple = async (props: DeleteAPI): Promise<Alert> => {
    const data: Request = {
        ItemIds: props.ids as string[],
    };
    log('data: ', data);
    try {
        const response = await loadPostAPICall(
            NewspapersAPI.Delete,
            data
        );
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
