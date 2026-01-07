
export interface IHoldListItem {
    id: string; // API returns a number. 
    name: string;
    priority: number;
}

export interface IHold extends IHoldListItem {
    description: string;
    holdCode: string;
    reportingOnly: boolean;
    isDataload: boolean;
}