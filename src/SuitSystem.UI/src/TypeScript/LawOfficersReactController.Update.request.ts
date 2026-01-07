/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestUsAddressModel } from "./RequestUsAddressModel";
import { RequestPhoneModel } from "./RequestPhoneModel";

export interface Request {
    Address: RequestUsAddressModel;
    Comment: string | null;
    Name: string;
    ContactName: string | null;
    DeputyName: string | null;
    Fax: RequestPhoneModel | null;
    Id: string;
    Phone: RequestPhoneModel | null;
    IsServiceOfficer: boolean;
}
