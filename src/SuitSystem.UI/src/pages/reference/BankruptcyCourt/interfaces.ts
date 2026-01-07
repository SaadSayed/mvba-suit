import { IListOption } from "../../../app/interfaces/IListOption";

export interface IBankruptcyCourt {
    city: string;
    state: IListOption;
    district: string;
    division: string;
    id: string;
}