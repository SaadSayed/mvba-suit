import { IAddress } from "../../../app/interfaces/IAddress";
import { IPhone } from "../../../app/interfaces/IPhone";

export interface ICommonBankruptcyTrustee {
    name: string
    address: IAddress;
    email: string;
    phone: IPhone;
    fax: IPhone;
    id: string;
}