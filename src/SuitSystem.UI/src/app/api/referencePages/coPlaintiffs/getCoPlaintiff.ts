import Debug from 'debug';
import { ReactResponseModel } from '../../../../TypeScript/CoPlaintiffsController.Get.response';
import { CommonCoPlaintiffModel } from '../../../../TypeScript/CommonCoPlaintiffModel';
import { ICoPlaintiff } from '../../../interfaces/ICoPlaintiff';
import { tranformCoPlaintiffModelToCoPlaintiff } from '../../../utilities/coPlaintiff/transformCoPlaintiffModelToCoPlaintiff';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { CoPlaintiffsAPI } from './constants';
const log = Debug('api:coPlaintiffs:getCoPlaintiff');

/**
 * Fetch Co-Plaintiff by Id 
 */
export const getCoPlaintiff = async (
    id: string,
): Promise<ICoPlaintiff> => {
    log("id: ", id);
    try {
        const response = await getAPI(`${CoPlaintiffsAPI.Get}${id}`);
        const responseData = response.data as ReactResponseModel<CommonCoPlaintiffModel>;
        checkResponseModel(responseData);
        return tranformCoPlaintiffModelToCoPlaintiff(responseData.Item);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
