import Debug from 'debug';
import { HoldModel } from '../../../TypeScript/HoldModel';
import { Request } from '../../../TypeScript/HoldsController.Update.request';
import { ReactResponseModel } from '../../../TypeScript/HoldsController.Update.response';
import { IHold } from '../../interfaces/IHold';
import { transformHoldModelToIHold } from '../../utilities/holds/transformHoldModelToIHold';
import { putAPI } from '../configuration/axiosMethodCalls';
import { checkResponseModel } from '../utils';
const log = Debug('app:holds:createHold');

export const updateHold = async (data: Request): Promise<IHold> => {
    try {
        const response = await putAPI(`/Holds/Update`, data);
        const dataResponse = response.data as ReactResponseModel<HoldModel>;
        checkResponseModel(dataResponse);
        return transformHoldModelToIHold(dataResponse.Item);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
