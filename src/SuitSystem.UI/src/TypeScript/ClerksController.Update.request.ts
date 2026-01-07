/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestUsAddressModel } from "./RequestUsAddressModel";
import { RequestPhoneModel } from "./RequestPhoneModel";

export interface Request {
    Address: RequestUsAddressModel | null;
    CourtesyTitleTypeKey: string | null;
    Fax: RequestPhoneModel | null;
    Id: string;
    Phone: RequestPhoneModel | null;
    Name: string;
}
