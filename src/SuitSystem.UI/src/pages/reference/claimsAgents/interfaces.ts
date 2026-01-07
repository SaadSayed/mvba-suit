import { IAddress } from "../../../app/interfaces/IAddress";
import { IPhone } from "../../../app/interfaces/IPhone";

export interface IClaimAgent {
    id: string;
    agentName: string;
    mailingAddress: IAddress; 
    shippingAddress: IAddress;
    phone: IPhone; 
    website: string;
}