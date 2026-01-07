
import { Alert } from '../../../../TypeScript/BankruptcyCaseHistoryReactController.DeleteComment.response';
import { Request } from '../../../../TypeScript/BankruptcyCaseHistoryReactController.DeleteComment.request';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyHistoryAPI } from './constants';
import { DeleteAPI } from '../../../stores/abstractStores/interfaces';

export const deleteEventComment = async (
    data: DeleteAPI
): Promise<Alert> => {

    // THe API only accepts one ID
    const request: Request = {
        EventId: data.ids[0] as string,
    }
    try {
        const response = await postAPI(BankruptcyHistoryAPI.DeleteEventHistoryComment, request);
        const dataResponse:Alert = response.data
    
        return dataResponse
  
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
