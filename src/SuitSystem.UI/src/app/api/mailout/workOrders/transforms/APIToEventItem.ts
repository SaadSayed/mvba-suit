import { WorkOrderEventModel } from "../../../../../TypeScript/WorkOrderEventModel";
import { WorkOrderEventTotalModel } from "../../../../../TypeScript/WorkOrderEventTotalModel";
import { IWorkOrderEventListItem } from "../../../../../pages/Mailouts/WorkOrders/WorkOrderTemplate/interface";
import { validateAndAlert } from "./validateAndAlert";

export function APIToEventItem(event: WorkOrderEventModel): IWorkOrderEventListItem {
    //validateAndAlert(event ?? {}, "Work Order Event Item");
    
    return {
        id: event.Id,
        propertyCount: event.PropertyCount,
        letterCount: event.LetterCount,
        runType: event.RunType.Key,
        transactionDate: new Date(event.TransactionDate),
        dataloadEventName: event.DataLoadEventName,
        totalBaseTax: event.TotalBaseTax,
        totalCalculatedTax: event.TotalCalculatedTax,
        envelopeCount: event.EnvelopeCount

    }
}