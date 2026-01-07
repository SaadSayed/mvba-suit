import exp from "constants";
import { IListOption } from "../../app/interfaces/IListOption";

export interface IJurisdiction {
    id: string;
    contractSortName: string;
    jurisdictionCode: string;
    key: string;
    contractLongName: string;
    county: IListOption;
    inactive: boolean;
    plaintiffLongName: string;
    displayOrderNumber: number;
}