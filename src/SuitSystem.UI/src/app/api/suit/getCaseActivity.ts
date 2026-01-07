import { StringListModel } from '../../../TypeScript/ListsController.GetSaleSearchHelp.response';
import { getAPI } from '../configuration/axiosMethodCalls';
import { SuitsAPI } from './constants';

export interface ISuitActivityEvent {
    id: string;
    eventDescription: string;
    eventUrl: string | null;
    user: string;
    createDate: string;
    formattedCreateDate: string | null;
    eventDate: string;
    formattedEventDate: string | null;
    //  "RollUp": false,
    //  "RollUpKey": "documentcreated_initialdisclosure",
    //   "ParentKey": null,
    //   "IsComment": false,
    //    "Show": true,
    ////  "Comment": null,
    // "EventCategory": "documents",
    // "CanEdit": false,
    caseId: string;
    controlNumber: string | null;
    caseNumber: string | null;
    // "CanModify": false,
    //  "EventType": null
}

export const  APIToSuitActivityEvent = (apiEvent: any): ISuitActivityEvent => {
    return {
        id: apiEvent.Id,
        eventDescription: apiEvent.EventDescription,
        eventUrl: apiEvent.EventUrl,
        user: apiEvent.User,
        createDate: apiEvent.CreateDate,
        formattedCreateDate: apiEvent.FormattedCreateDate,
        eventDate: apiEvent.EventDate,
        formattedEventDate: apiEvent.FormattedEventDate,
        caseId: apiEvent.CaseId,
        controlNumber: apiEvent.ControlNumber,
        caseNumber: apiEvent.CaseNumber,
    }
}

export const getCaseActivity = async (): Promise<ISuitActivityEvent[]> => {
    try {
        const response = await getAPI(SuitsAPI.GetCaseActivity);
        return response.data.Events.map(APIToSuitActivityEvent);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
