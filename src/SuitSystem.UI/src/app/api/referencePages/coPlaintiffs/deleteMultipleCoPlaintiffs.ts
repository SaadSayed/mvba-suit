import Debug from 'debug';
import { Request } from "../../../../TypeScript/CoPlaintiffsController.Delete.request";
import { Alert } from "../../../../TypeScript/CoPlaintiffsController.Delete.response";
import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { CoPlaintiffsAPI } from './constants';
import { DeleteAPI } from '../../../stores/abstractStores/interfaces';

const log = Debug('api:coPlaintiffs:deleteMultipleCoPlaintiffs');

/**
 * Delete CoPlaintiffs
 * @param data Request
 * @returns 
 */
export const deleteMultipleCoPlaintiffs = async (
    props: DeleteAPI
): Promise<Alert> => {
    const data: Request = {
        ItemIds: props.ids as string[],
    };
    log('data: ', data);
    try {
        const response = await loadPostAPICall(CoPlaintiffsAPI.Delete, data);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
