import Debug from 'debug';
import { ClerkModel } from '../../../../TypeScript/ClerkModel';
import { ReactResponseModel } from '../../../../TypeScript/ClerksController.Get.response';
import { IClerk } from '../../../interfaces/IClerk';
import { transformClerkModelToClerk } from './transformClerkModelToClerk';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { CLERK_LOG, ClerksAPI } from './constants';
import { checkResponseModel } from '../../utils';

const log = Debug(`${CLERK_LOG}getClerk`);

/**
 * Get Clerk by Id 
 */
export const getClerk = async (
    id: string
): Promise<IClerk> => {
    try {
        const response = await getAPI(`${ClerksAPI.Get}${id}`);
        const dataResponse = response.data as ReactResponseModel<ClerkModel>;
        checkResponseModel(dataResponse);
        return transformClerkModelToClerk(dataResponse.Item);
  

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
