/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { ReactGlobalAddressModelWithCounty } from "./ReactGlobalAddressModelWithCounty";
import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface CommonServicePartyReactModel {
    Description: string;
    Id: string;
    ServiceAddress: ReactGlobalAddressModelWithCounty;
    ServiceParty: string;
    ServicePartyType: KeyAndDescriptionReactModel;
    CanDownloadLabel: boolean;
}
