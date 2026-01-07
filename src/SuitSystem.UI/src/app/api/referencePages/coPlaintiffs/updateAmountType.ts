import Debug from 'debug';
import { Request } from '../../../../TypeScript/CoPlaintiffAmountTypesController.UpdateAmountType.request';
import { ReactResponseModel } from '../../../../TypeScript/CoPlaintiffAmountTypesController.UpdateAmountType.response';
import { IAmountTypeFormData } from '../../../../pages/reference/CoPlaintiffs/Edit/NewAmountType/interfaces';
import { ICoPlaintiffAmountType } from '../../../interfaces/ICoPlaintiff';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { CoPlaintiffAmountTypeModel } from '../../../../TypeScript/CoPlaintiffAmountTypeModel';
import { tranformCoPlaintiffAmountTypeAmountType } from '../../../utilities/coPlaintiff/transformCoPlaintiffModelToCoPlaintiff';
import { checkResponseModel } from '../../utils';

const log = Debug('api:coPlaintiffs:updateAmountType');
/**
 * Create CoPlaintiff
 * @param data Request
 * @returns
 */
export const updateAmountType = async (
    formData: IAmountTypeFormData,
    amountTypeId: string,
): Promise<ICoPlaintiffAmountType> => {
    log('data: ', formData);
    const data: Request = {
        Id: amountTypeId,
        Description: formData.Description,
        Fee: formData.Fee,
        Inactive: formData.Inactive,
    }
    try {
        // Should be PUT issue #519
        const response = await putAPI(`/CoPlaintiffAmountTypes/UpdateAmountType`, data);
        const responseData: ReactResponseModel<CoPlaintiffAmountTypeModel> = response.data
        checkResponseModel(responseData);
        return  tranformCoPlaintiffAmountTypeAmountType(responseData.Item);
 
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
