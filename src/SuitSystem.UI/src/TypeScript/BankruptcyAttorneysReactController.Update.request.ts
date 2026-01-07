/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestPhoneModel } from "./RequestPhoneModel";
import { RequestUsAddressModel } from "./RequestUsAddressModel";

export interface Request {
    Id: string;
    Name: string;
    FirmName: string | null;
    Email: string | null;
    Phone: RequestPhoneModel | null;
    Fax: RequestPhoneModel | null;
    Address: RequestUsAddressModel | null;
    ServiceTypeKey: string | null;
    LinkedParticipants: string[] | null;
    Inactive: boolean;
}
