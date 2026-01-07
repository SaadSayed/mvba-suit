import Debug from 'debug';
import { Request } from '../../../../TypeScript/CoPlaintiffsController.Create.request';
import { ReactResponseModel } from '../../../../TypeScript/CoPlaintiffsController.Create.response';
import { CommonCoPlaintiffModel } from '../../../../TypeScript/CommonCoPlaintiffModel';
import { CoPlaintiffFormData } from '../../../../pages/reference/CoPlaintiffs/Edit/interfaces';
import { ICoPlaintiff } from '../../../interfaces/ICoPlaintiff';
import { tranformCoPlaintiffModelToCoPlaintiff } from '../../../utilities/coPlaintiff/transformCoPlaintiffModelToCoPlaintiff';
import { transformFormDataToRequest } from '../../../utilities/coPlaintiff/transfromFormDataToRequest';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { CoPlaintiffsAPI } from './constants';

const log = Debug('api:coPlaintiffs:createCoPlaintiff');

/**
 * Create CoPlaintiff
 * @param data Request
 * @returns
 */
export const createCoPlaintiff = async (
    formData: CoPlaintiffFormData,
): Promise<ICoPlaintiff> => {
    log('data: ', formData);

    try {
        // NOTE: The Save Request is called a Response Model in the API
        const data: Request =
            transformFormDataToRequest(formData);
        const response = await postAPI(CoPlaintiffsAPI.Create, data);
        const responseData = response.data as ReactResponseModel<CommonCoPlaintiffModel>;
        checkResponseModel(responseData);
        return tranformCoPlaintiffModelToCoPlaintiff(responseData.Item);
   

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
