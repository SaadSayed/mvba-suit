import { IListOption } from "../../../interfaces/IListOption";

export interface IBankruptcySearchClaim {
    date: Date;
    description: string;
}
export interface IBankruptcySearchObjection {
    date: Date;
    description: string;
}

export interface IBankruptcySearch {
    baseTax: string;
    totalDue: string;
    totalClaimed: string;
    dateFiled: string;
    caseNumber: string;
    id: string;
    caseStatus: IListOption;
    court: string;
    dateCreated: string;
    claimants: string[];
    debtors: string[];
    chapterType: string;
    claims: IBankruptcySearchClaim[];
    objections: IBankruptcySearchObjection[];
    caseAlert: string;
}
