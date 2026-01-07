import Debug from 'debug';
import { Request } from "../../../../TypeScript/ClerksController.Delete.request";
import { Alert } from "../../../../TypeScript/ClerksController.Delete.response";

import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { CLERK_LOG, ClerksAPI } from './constants';
import { DeleteAPI } from '../../../stores/abstractStores/interfaces';

const log = Debug(`${CLERK_LOG}deleteMultipleClerks`);

/**
 * Delete Clerks
 * @param data Request
 * @returns 
 */
export const deleteMultipleClerks = async (
    props: DeleteAPI
): Promise<Alert> => {
    const request: Request = {
        ItemIds: props.ids as string[],
    };
    log('data: ', request);
    try {
        const response = await loadPostAPICall(ClerksAPI.Delete, request);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
