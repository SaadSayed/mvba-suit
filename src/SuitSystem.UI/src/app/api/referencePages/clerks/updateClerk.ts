import Debug from 'debug';
import { ClerkModel } from "../../../../TypeScript/ClerkModel";
import { Request } from '../../../../TypeScript/ClerksController.Update.request';
import { ReactResponseModel } from '../../../../TypeScript/ClerksController.Update.response';
import { IClerkFormData } from '../../../../pages/reference/Clerks/Edit/interfaces';
import { IClerk } from '../../../interfaces/IClerk';
import { convertEditFormToAPIUpdateRequest } from '../../../stores/clerkStore/convertEditFormToAPIUpdateRequest';
import { transformClerkModelToClerk } from './transformClerkModelToClerk';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { CLERK_LOG, ClerksAPI } from './constants';
import { checkResponseModel } from '../../utils';

const log = Debug(`${CLERK_LOG}updateClerk`);

/**
 * Update Clerk
 * @param data Request
 * @returns
 */
export const updateClerk = async (
    formData: IClerkFormData,
    id: string
): Promise<IClerk> => {
    log('data: ', formData);
    try {
        const data: Request = convertEditFormToAPIUpdateRequest(
            formData,
            id
        );
        const response = await putAPI(ClerksAPI.Update, data);
        const responseData = response.data as ReactResponseModel<ClerkModel>;
        checkResponseModel(responseData);
        return transformClerkModelToClerk(responseData.Item);

    // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
