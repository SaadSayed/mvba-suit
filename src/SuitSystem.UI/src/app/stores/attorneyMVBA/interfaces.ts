import { IAddress } from "../../interfaces/IAddress";
import { IListOption } from "../../interfaces/IListOption";

export interface IMVBAAttorney {
    barNumber: string;
    signatureEmail: string;
    gender: IListOption;
    email: string;
    name: string;
    eFileTexasServiceContactGuid: string;
    eFileTexasGuid: string;
    id: string;
    eFileTexasServiceContactEmail:string;
    isDefaultBankruptcyAttorney: boolean;
    mailingAddress: IAddress;
}
