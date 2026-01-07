import Debug from 'debug';
import { HoldModel } from '../../../TypeScript/HoldModel';
import { ReactResponseModel } from '../../../TypeScript/HoldsController.Get.response';
import { IHold } from '../../interfaces/IHold';
import { transformHoldModelToIHold } from '../../utilities/holds/transformHoldModelToIHold';
import { getAPI } from '../configuration/axiosMethodCalls';
import { checkResponseModel } from '../utils';
const log = Debug('app:holds:getHold');

export const getHold = async (id: string): Promise<IHold> => {
    try {
        const response = await getAPI(`/Holds/Get/${id}`);
        const dataResponse = response.data as ReactResponseModel<HoldModel>;
        checkResponseModel(dataResponse);
        return transformHoldModelToIHold(
            dataResponse.Item
        );
 
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
