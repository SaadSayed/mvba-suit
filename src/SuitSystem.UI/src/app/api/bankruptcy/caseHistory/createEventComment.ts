
import { IBankruptcyCaseHistory } from '../../../../pages/Bankruptcy/CaseHistory/interface';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyCaseHistoryReactController.CreateComment.response';
import { Request } from '../../../../TypeScript/BankruptcyCaseHistoryReactController.CreateComment.request';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { BankruptcyHistoryAPI } from './constants';
import { APIToBankruptcyEventHistory } from './transforms';
import { BankruptcyHistoryEventReactModel } from '../../../../TypeScript/BankruptcyHistoryEventReactModel';


export const createEventComment = async (
    data: { Comment: string },
    bankruptcyCaseId: string 
): Promise<IBankruptcyCaseHistory> => {
    const request: Request = {
        BankruptcyCaseId: bankruptcyCaseId,
        Comment: data.Comment
    }
    try {
        const response = await postAPI(BankruptcyHistoryAPI.CreateEventHistoryComment, request);
        const dataResponse: ReactResponseModel<BankruptcyHistoryEventReactModel> = response.data
        checkResponseModel(dataResponse);
        return APIToBankruptcyEventHistory(dataResponse.Item as BankruptcyHistoryEventReactModel)
  
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
