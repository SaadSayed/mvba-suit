/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestGlobalAddressModelWithCounty } from "./RequestGlobalAddressModelWithCounty";

export interface Request {
    Id: string;
    ServiceParty: string | null;
    ServiceAddress: RequestGlobalAddressModelWithCounty;
    ServicePartyTypeKey: string;
    Description: string;
}
