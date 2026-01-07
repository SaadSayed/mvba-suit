import { IWorkOrderEventListItem } from "../../WorkOrderTemplate/interface";
import { compareAsc, format } from 'date-fns';

export function getRunHistoryArr(event: IWorkOrderEventListItem): string[] {
    return [
        format(event.transactionDate, 'MM/dd/YYY h:mm aaa'),
        event.runType,
        event.dataloadEventName,
        event.envelopeCount.toString(),
        event.letterCount.toString(),
        event.propertyCount.toString(),
        event.totalBaseTax,
        event.totalCalculatedTax
    ];
}