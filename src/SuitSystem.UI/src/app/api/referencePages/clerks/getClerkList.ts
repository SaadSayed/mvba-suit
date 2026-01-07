import Debug from 'debug';
import { ClerkModel } from '../../../../TypeScript/ClerkModel';
import { ReactResponseListModel } from '../../../../TypeScript/ClerksController.List.response';
import { IClerk } from '../../../interfaces/IClerk';
import { transformClerkModelArrayToClerkArray } from './transformClerkModelToClerk';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseListModel } from '../../utils';
import { CLERK_LOG, ClerksAPI } from './constants';

const log = Debug(`${CLERK_LOG}getClerkList`);

export const getClerkList = async (): Promise<IClerk[]> => {
    try {
        const response = await getAPI(ClerksAPI.List);
        const dataResponse: ReactResponseListModel<ClerkModel> =
            response.data;
        checkResponseListModel(dataResponse);
        return transformClerkModelArrayToClerkArray(
            dataResponse.Items // Items is the ClerkModel[]
        );
 
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
