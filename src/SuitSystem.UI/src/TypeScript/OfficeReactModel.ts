/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { ReactPhoneModel } from "./ReactPhoneModel";
import { ReactUsAddressModel } from "./ReactUsAddressModel";
import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface OfficeReactModel {
    AlternatePhoneNumber: ReactPhoneModel;
    FaxNumber: ReactPhoneModel;
    MailingAddress: ReactUsAddressModel;
    Name: string;
    Comment: string;
    OfficeType: KeyAndDescriptionReactModel;
    PhoneNumber: ReactPhoneModel;
    ShippingAddress: ReactUsAddressModel;
    Key: string;
    Id: string;
}
