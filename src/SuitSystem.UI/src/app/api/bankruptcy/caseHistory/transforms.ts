
import { BankruptcyCaseEventType, IBankruptcyCaseHistory, IEventUrl } from "../../../../pages/Bankruptcy/CaseHistory/interface";
import { AngularSuitRoutes } from "../../../../pages/Suits/routes";
import { BankruptcyHistoryEventReactModel } from "../../../../TypeScript/BankruptcyHistoryEventReactModel";
import { UrlInfo } from "../../../../TypeScript/UrlInfo";
import { IListOption } from "../../../interfaces/IListOption";
import { APIKeyAndDescriptionToListOption } from "../../../utilities/listOption/APIKeyAndDescriptionToListOption";

/**
 * There is only one type of event link. 
 *  It's either a link to a suit or it's not a link at all.
 * @param info 
 * @returns 
 */
export function APIEventURLToEventURL(info: UrlInfo): IEventUrl {
    if (!info.PageId || !info.ItemId) {
        return { itemType: '', itemId: '', route: '' }
    }
    return {
        itemType: 'suit',
        itemId: info.ItemId,
        route: `${AngularSuitRoutes.SuiteCase}${info.ItemId}`
    }
}

export function APIToBankruptcyEventHistory(e: BankruptcyHistoryEventReactModel): IBankruptcyCaseHistory {
    return {
        id: e.Id,
        eventDescription:e.EventDescription,
        eventUrl: APIEventURLToEventURL(e.EventUrl),
        createDate:e.CreateDate ? new Date(e.CreateDate) : '',
        eventDate: e.EventDate ? new Date(e.EventDate) : '',
        eventCategory: APIKeyAndDescriptionToListOption(e.EventCategory) as IListOption<BankruptcyCaseEventType>,
        user: APIKeyAndDescriptionToListOption(e.User),
    }
}