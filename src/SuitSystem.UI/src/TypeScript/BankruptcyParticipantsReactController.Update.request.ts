/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestUsAddressModel } from "./RequestUsAddressModel";
import { RequestPhoneModel } from "./RequestPhoneModel";

export interface Request {
    Id: string;
    CustomParticipantType: string | null;
    Name: string;
    Ssn: string | null;
    CorporateTaxId: string | null;
    Email: string | null;
    AKAs: string[] | null;
    FKAs: string[] | null;
    IsProSe: boolean;
    Address: RequestUsAddressModel | null;
    ParticipantType: string;
    ServiceTypeKey: string | null;
    LinkedAttorneys: string[] | null;
    Fax: RequestPhoneModel | null;
    Phone: RequestPhoneModel | null;
}
