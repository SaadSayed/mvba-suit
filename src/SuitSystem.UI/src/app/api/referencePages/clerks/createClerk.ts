import Debug from 'debug';
import { ClerkModel } from '../../../../TypeScript/ClerkModel';
import { Request } from "../../../../TypeScript/ClerksController.Create.request";
import { ReactResponseModel } from "../../../../TypeScript/ClerksController.Create.response";
import { IClerkFormData } from '../../../../pages/reference/Clerks/Edit/interfaces';
import { IClerk } from '../../../interfaces/IClerk';
import { convertNewFormToAPICreateRequest } from '../../../stores/clerkStore/convertNewFormToAPICreateRequest';
import { transformClerkModelToClerk } from './transformClerkModelToClerk';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { CLERK_LOG, ClerksAPI } from './constants';
import { checkResponseModel } from '../../utils';

const log = Debug(`${CLERK_LOG}createClerk`);

/**
 * Create Clerk
 * @param data Request
 * @returns 
 */
export const createClerk= async (
    formData: IClerkFormData,
): Promise<IClerk> => {
    log('data: ', formData);

    try {
        const data: Request = convertNewFormToAPICreateRequest(formData);
        const response = await postAPI(ClerksAPI.Create, data);
        const responseData = response.data as ReactResponseModel<ClerkModel>;
        checkResponseModel(responseData);
        return transformClerkModelToClerk(responseData.Item);;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
