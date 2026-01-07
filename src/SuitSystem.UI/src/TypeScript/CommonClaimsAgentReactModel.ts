/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { ReactUsAddressModel } from "./ReactUsAddressModel";
import { ReactPhoneModel } from "./ReactPhoneModel";

export interface CommonClaimsAgentReactModel {
    Id: string;
    AgentName: string;
    MailingAddress: ReactUsAddressModel;
    ShippingAddress: ReactUsAddressModel;
    Phone: ReactPhoneModel;
    Website: string;
    Inactive: boolean;
    CanDownloadLabel: boolean;
}
