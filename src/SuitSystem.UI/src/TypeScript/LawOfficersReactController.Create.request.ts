/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestUsAddressModel } from "./RequestUsAddressModel";
import { RequestPhoneModel } from "./RequestPhoneModel";

export interface Request {
    Address: RequestUsAddressModel;
    Comment: string | null;
    ContactName: string | null;
    CountyKey: string;
    DeputyName: string | null;
    Fax: RequestPhoneModel | null;
    LawOfficerTypeKey: string;
    Name: string;
    Phone: RequestPhoneModel | null;
    PrecinctNumber: string | null;
    IsServiceOfficer: boolean;
}
