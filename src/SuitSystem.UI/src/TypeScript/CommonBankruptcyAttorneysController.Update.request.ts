/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestPhoneModel } from "./RequestPhoneModel";
import { RequestUsAddressModel } from "./RequestUsAddressModel";

export interface Request {
    Id: string;
    FirmName: string | null;
    Name: string;
    Email: string | null;
    Phone: RequestPhoneModel | null;
    Fax: RequestPhoneModel | null;
    Address: RequestUsAddressModel | null;
}
