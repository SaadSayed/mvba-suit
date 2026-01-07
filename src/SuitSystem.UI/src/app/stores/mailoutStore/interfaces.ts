import { IListOption } from "../../interfaces/IListOption";

export interface IWorkOrderSearchFilter {
    jurisdictions: IListOption[];
    letterTemplates: IListOption[];
    status: string;
    months: IListOption[];
    years: IListOption[];
}

export type SortByParams = 'JurisdictionName' | 'LetterTemplate' | 'Status' | 'LetterDate' | '';

export interface IWorkOrderSearch {
    searchTerm: string;
    sortBy: SortByParams;
    orderByDescending: boolean;
    filter: IWorkOrderSearchFilter;
}
