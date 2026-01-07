import { IListOption } from "../../../interfaces/IListOption";

export interface IBankruptcySearchPropertyAccounts {
    id: string; // enterprisePropertyAccountId
    geoNumber: string;
    ownerKey: string;
    propertyDescription: string;
    address: string;
    jurisdiction: IListOption;
    subjurisdiction: IListOption;
    baseTax: string;
    holds: IListOption[];
    existingCases: IListOption[];
    causeNumber: string;
    bankruptcyCaseNumber: string;
    lastWorksheet: string;
    lastUserComment: string;
    returnDate: string;
    yearsDue: string;
    judgmentDate: string;
    dateFiled: Date | string;
    lastAction: string;
    accountNumber: string;
    ownerName: string;
    totalDue: string;
    dataLoadDate: Date | string;
    dataLoadFileName: string;
}