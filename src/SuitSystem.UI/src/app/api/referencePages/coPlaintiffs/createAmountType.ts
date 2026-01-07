import Debug from 'debug';
import { Request } from '../../../../TypeScript/CoPlaintiffAmountTypesController.AddAmountType.request';
import {  ReactResponseModel } from '../../../../TypeScript/CoPlaintiffAmountTypesController.AddAmountType.response';
import { IAmountTypeFormData } from '../../../../pages/reference/CoPlaintiffs/Edit/NewAmountType/interfaces';
import { ICoPlaintiffAmountType } from '../../../interfaces/ICoPlaintiff';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { tranformCoPlaintiffAmountTypeAmountType } from '../../../utilities/coPlaintiff/transformCoPlaintiffModelToCoPlaintiff';
import { CoPlaintiffAmountTypeModel } from '../../../../TypeScript/CoPlaintiffAmountTypeModel';
import { checkResponseModel } from '../../utils';

const log = Debug('api:coPlaintiffs:createAmountType');
/**
 * Create CoPlaintiff
 * @param data Request
 * @returns
 */
export const createAmountType = async (
    formData: IAmountTypeFormData,
    coPlaintiffId: string
): Promise<ICoPlaintiffAmountType> => {
    log('data: ', formData);

    try {
        const data: Request = {
            CoPlaintiffId: coPlaintiffId,
            Description: formData.Description,
            Fee: formData.Fee,
            Inactive: formData.Inactive,
        }
        const response = await postAPI(`/CoPlaintiffAmountTypes/AddAmountType`, data);
        const responseData: ReactResponseModel<CoPlaintiffAmountTypeModel> = response.data;
        checkResponseModel(responseData);
        return  tranformCoPlaintiffAmountTypeAmountType(responseData.Item);
 
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
