/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestGlobalAddressModel } from "./RequestGlobalAddressModel";
import { RequestPhoneModel } from "./RequestPhoneModel";
import { RequestGlobalAddressModelWithCounty } from "./RequestGlobalAddressModelWithCounty";

export interface Request {
    Alias: string | null;
    BusinessIncorporationStateKey: string | null;
    BusinessStatusKey: string | null;
    CapacityKey: string;
    CommonServicePartyId: string | null;
    DefendantTypeKey: string;
    Information: string | null;
    LienReference: string | null;
    MailingAddress: RequestGlobalAddressModel | null;
    Name: string;
    Phone: RequestPhoneModel | null;
    SecretaryOfStateTypeKey: string | null;
    ServiceParty: string | null;
    ServiceAddress: RequestGlobalAddressModelWithCounty | null;
    ServicePartyTypeKey: string;
    ServiceTypeKey: string;
    Description: string;
    SpecialInstructions: string | null;
    Id: string;
}
