/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestUsAddressModel } from "./RequestUsAddressModel";
import { RequestPhoneModel } from "./RequestPhoneModel";

export interface Request {
    Address: RequestUsAddressModel | null;
    County: string;
    Fax: RequestPhoneModel | null;
    Id: string;
    Name: string;
    Comment: string | null;
    ContactName: string | null;
    Phone: RequestPhoneModel | null;
    Email: string | null;
    PublicationDay: string | null;
}
