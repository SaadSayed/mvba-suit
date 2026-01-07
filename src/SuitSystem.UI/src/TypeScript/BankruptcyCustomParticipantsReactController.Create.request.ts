/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestUsAddressModel } from "./RequestUsAddressModel";
import { RequestPhoneModel } from "./RequestPhoneModel";

export interface Request {
    BankruptcyCaseId: string;
    Name: string;
    Email: string | null;
    Address: RequestUsAddressModel | null;
    ServiceTypeKey: string | null;
    LinkedAttorneys: string[] | null;
    Fax: RequestPhoneModel | null;
    Phone: RequestPhoneModel | null;
    CustomParticipantType: string;
}
