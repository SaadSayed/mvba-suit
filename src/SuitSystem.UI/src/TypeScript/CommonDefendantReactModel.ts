/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";
import { ReactGlobalAddressModel } from "./ReactGlobalAddressModel";
import { ReactPhoneModel } from "./ReactPhoneModel";
import { ReactGlobalAddressModelWithCounty } from "./ReactGlobalAddressModelWithCounty";

export interface CommonDefendantReactModel {
    Alias: string;
    BusinessIncorporationState: KeyAndDescriptionReactModel;
    BusinessStatus: KeyAndDescriptionReactModel;
    Capacity: KeyAndDescriptionReactModel;
    DefendantType: KeyAndDescriptionReactModel;
    Description: string;
    Id: string;
    Information: string;
    LienReference: string;
    MailingAddress: ReactGlobalAddressModel;
    Name: string;
    Phone: ReactPhoneModel;
    SecretaryOfStateType: KeyAndDescriptionReactModel;
    ServiceAddress: ReactGlobalAddressModelWithCounty;
    CommonServiceParty: KeyAndDescriptionReactModel;
    ServiceParty: string;
    ServicePartyType: KeyAndDescriptionReactModel;
    ServiceType: KeyAndDescriptionReactModel;
    SpecialInstructions: string;
    HasMailingAddress: boolean;
    CanDownloadLabel: boolean;
}
