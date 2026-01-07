/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";
import { ReactUsAddressModel } from "./ReactUsAddressModel";
import { ReactPhoneModel } from "./ReactPhoneModel";

export interface ClerkModel {
    CanDownloadLabel: boolean;
    ClerkType: KeyAndDescriptionReactModel;
    County: KeyAndDescriptionReactModel;
    DateLastUpdated: string;
    LastUpdatedBy: KeyAndDescriptionReactModel;
    Address: ReactUsAddressModel;
    CourtesyTitleType: KeyAndDescriptionReactModel;
    Fax: ReactPhoneModel;
    Id: string;
    Name: string;
    Phone: ReactPhoneModel;
}
