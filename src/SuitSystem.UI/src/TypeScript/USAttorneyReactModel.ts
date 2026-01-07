/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { ReactUsAddressModelWithCounty } from "./ReactUsAddressModelWithCounty";
import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface USAttorneyReactModel {
    Address: ReactUsAddressModelWithCounty;
    CourtDistrict: KeyAndDescriptionReactModel;
    CourtDivision: string;
    Id: string;
    CanDownloadLabel: boolean;
}
