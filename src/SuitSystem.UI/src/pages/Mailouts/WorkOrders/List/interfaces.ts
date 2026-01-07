
export type StatusType  ="Failed" | "Ready For Processing" | "Processed";
export interface IWorkOrderListItem {
    id: string; 
    eventId: string;
    jurisdictionName: string;
    letterTemplateName: string;
    status: StatusType;
    letterDate: Date | null;
    letterCount: string;
    propertyCount: string;
}