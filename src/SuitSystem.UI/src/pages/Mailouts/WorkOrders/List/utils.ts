import { WorkOrderListItemModel } from "../../../../TypeScript/WorkOrderListItemModel";
import { IWorkOrderListItem, StatusType } from "./interfaces";

export function transformAPIToWorkOrderListItem(api: WorkOrderListItemModel): IWorkOrderListItem {
    return {
        id: api.Id,
        eventId: api.EventId ?? '',
        jurisdictionName: api.JurisdictionName,
        letterTemplateName: api.LetterTemplateName,
        status: api.Status as StatusType,
        letterDate: api.LetterDate ? new Date(api.LetterDate) : null,
        letterCount: api.LetterCount ? `${api.LetterCount}` : '0',
        propertyCount: api.PropertyCount ? `${api.PropertyCount}` : '0',
    };
}