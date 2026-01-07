import Debug from 'debug';
import { Request } from '../../../../TypeScript/CoPlaintiffsController.Update.request';
import { ReactResponseModel } from '../../../../TypeScript/CoPlaintiffsController.Update.response';
import { CommonCoPlaintiffModel } from '../../../../TypeScript/CommonCoPlaintiffModel';
import { CoPlaintiffFormData } from '../../../../pages/reference/CoPlaintiffs/Edit/interfaces';
import { ICoPlaintiff } from '../../../interfaces/ICoPlaintiff';
import { tranformCoPlaintiffModelToCoPlaintiff } from '../../../utilities/coPlaintiff/transformCoPlaintiffModelToCoPlaintiff';
import { transformFormDataToRequest } from '../../../utilities/coPlaintiff/transfromFormDataToRequest';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { CoPlaintiffsAPI } from './constants';

const log = Debug('api:coPlaintiffs:updateCoPlaintiff');
/**
 * Update CoPlaintiff
 * @param data Request
 * @returns
 */
export const updateCoPlaintiff = async (
    formData: CoPlaintiffFormData,
    id: string,
): Promise<ICoPlaintiff> => {
    log('data: ', formData);

    try {
        const data: Request =
            transformFormDataToRequest(formData, id);
        const response = await putAPI(CoPlaintiffsAPI.Update, data);
        const responseData = response.data as ReactResponseModel<CommonCoPlaintiffModel>;
        checkResponseModel(responseData);
        return tranformCoPlaintiffModelToCoPlaintiff(responseData.Item);
   
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
