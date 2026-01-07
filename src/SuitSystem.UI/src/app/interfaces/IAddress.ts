import { IListOption } from './IListOption';

export interface IBaseAddress {
    country?: IListOption;
    careOf?: string;
    city?: string;
    street?: string;
    state?: IListOption;
    postalCode?: string;
    zipCode?: string;
    zipPlus?: string;
}

export interface IAddress extends IBaseAddress {
    county?: string; // IListOption;
    singleLineAddress: string;
}