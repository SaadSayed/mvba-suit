/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestUsAddressModel } from "./RequestUsAddressModel";
import { RequestPhoneModel } from "./RequestPhoneModel";

export interface Request {
    AgentName: string;
    MailingAddress: RequestUsAddressModel | null;
    ShippingAddress: RequestUsAddressModel | null;
    Phone: RequestPhoneModel | null;
    Website: string | null;
    Inactive: boolean;
    Id: string;
}
