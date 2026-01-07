/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestPhoneModel } from "./RequestPhoneModel";
import { RequestUsAddressModel } from "./RequestUsAddressModel";

export interface Request {
    Id: string;
    Name: string;
    PhoneNumber: RequestPhoneModel;
    FaxNumber: RequestPhoneModel | null;
    AlternatePhoneNumber: RequestPhoneModel | null;
    MailingAddress: RequestUsAddressModel;
    ShippingAddress: RequestUsAddressModel | null;
    Comment: string | null;
    OfficeTypeKey: string;
}
