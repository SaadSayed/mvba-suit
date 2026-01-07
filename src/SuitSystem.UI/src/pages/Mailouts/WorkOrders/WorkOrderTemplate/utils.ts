import { format } from "date-fns/format";
import { IWorkOrder } from "./interface";

export function createWorkOrderTitle(workOrder: IWorkOrder | undefined): string {
    if (!workOrder) return 'Work Order';
    return `${workOrder.jurisdictionName ?? 'Work Order'} (${workOrder.jurisdictionCode?? ''})`;
}

export function createWorkOrderSubtitle(workOrder: IWorkOrder | undefined): string {
    if (!workOrder) return '';
    const date = workOrder.letterDate ? format(workOrder.letterDate, 'MM/dd/yyyy') : '';
    return `${workOrder.letterCode ?? 'Work Order'} (${workOrder.letterTemplateName?? ''}) ${date ?? ''}`;
}

export function createWorkOrderTabTitle(workOrder: IWorkOrder | undefined): string {
    if (!workOrder) return 'Work Order';
    const date = workOrder.letterDate ? format(workOrder.letterDate, 'MM/dd/yyyy') : '';
    return `${workOrder.jurisdictionCode ?? ''} ${workOrder.letterCode ?? ''} ${date ?? ''}`;
}