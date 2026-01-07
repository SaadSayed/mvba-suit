import { IAddress } from "../../../app/interfaces/IAddress";
import { IPhone } from "../../../app/interfaces/IPhone";

export interface ICommonBankruptcyAttorney {
    address: IAddress;
    email: string;
    fax: IPhone;
    firmName: string;
    name: string;
    phone: IPhone;
    id: string;
}