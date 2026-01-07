import { IAddress } from "../../../app/interfaces/IAddress";
import { IPhone } from "../../../app/interfaces/IPhone";
import { IListOption } from "../../../app/interfaces/IListOption";

export interface INewspaper {
    id: string;
    address: IAddress;
    comment?: string;
    contactName: string;
    county: IListOption;
    email?: string;
    fax: IPhone;
    name: string;
    phone: IPhone;
    publicationDay?: string;
    canDownloadLabel: boolean;
}