/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { ReactUsAddressModel } from "./ReactUsAddressModel";
import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";
import { ReactPhoneModel } from "./ReactPhoneModel";

export interface LawOfficerReactModel {
    Address: ReactUsAddressModel;
    Comment: string;
    ContactName: string;
    County: KeyAndDescriptionReactModel;
    DeputyName: string;
    Fax: ReactPhoneModel;
    Id: string;
    LawOfficerType: KeyAndDescriptionReactModel;
    Name: string;
    Phone: ReactPhoneModel;
    PrecinctNumber: string;
    DateLastUpdated: string;
    IsServiceOfficer: boolean;
    LastUpdatedBy: KeyAndDescriptionReactModel;
    CanDownloadLabel: boolean;
}
