import { IAddress } from "./IAddress";
import { IListOption } from "./IListOption";
import { IPhone } from "./IPhone";

export interface IClerk {
    address: IAddress;
    canDownloadLabel: boolean;
    clerkType: IListOption;
    county: IListOption;
    courtesyTitle?: IListOption;
    dateLastUpdated?: Date;
    fax: IPhone;
    id: string;
    name: string;
    phone: IPhone;
    lastUpdatedBy: IListOption;
}
