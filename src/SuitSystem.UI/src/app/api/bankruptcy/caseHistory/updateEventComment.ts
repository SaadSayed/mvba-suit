
import { IBankruptcyCaseHistory } from '../../../../pages/Bankruptcy/CaseHistory/interface';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyCaseHistoryReactController.UpdateComment.response';
import { Request } from '../../../../TypeScript/BankruptcyCaseHistoryReactController.UpdateComment.request';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { BankruptcyHistoryAPI } from './constants';
import { APIToBankruptcyEventHistory } from './transforms';
import { BankruptcyHistoryEventReactModel } from '../../../../TypeScript/BankruptcyHistoryEventReactModel';


export const updateEventComment = async (
    data: { Comment: string },
    eventId: string 
): Promise<IBankruptcyCaseHistory> => {
    const request: Request = {
        EventId: eventId,
        Comment: data.Comment
    }
    try {
        const response = await putAPI(BankruptcyHistoryAPI.UpdateEventHistoryComment, request);
        const dataResponse: ReactResponseModel<BankruptcyHistoryEventReactModel> = response.data
        checkResponseModel(dataResponse);
        return APIToBankruptcyEventHistory(dataResponse.Item as BankruptcyHistoryEventReactModel)
  
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
