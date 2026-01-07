import Debug from 'debug';
import { JurisdictionDefaultModel } from '../../../../TypeScript/JurisdictionDefaultModel';

import { IJurisdictionDefault } from '../../../../pages/Mailouts/JurisdictionDefaults/interfaces';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { JurisdictionDefaultAPI } from './constants';
import { APIToJurisdictionDefault } from './transforms';
import { ReactResponseModel } from '../../../../TypeScript/JurisdictionDefaultsController.Get.response';
const log = Debug('api:mailouts:getJurisdictionDefault');

export const getJurisdictionDefault = async (
    id: string
): Promise<IJurisdictionDefault> => {
    try {
        const response = await getAPI(
            `${JurisdictionDefaultAPI.Get}${id}`
        );
        log(`get by id: ${id} `, response.data);
        const responseData: ReactResponseModel<JurisdictionDefaultModel> = response.data;
        checkResponseModel<JurisdictionDefaultModel>(responseData);
        const Item = responseData.Item;
        return APIToJurisdictionDefault(Item);
     
    } catch (error: any) {
        return error?.response;
    }
};
