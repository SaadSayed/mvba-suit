/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { ReactUsAddressModel } from "./ReactUsAddressModel";
import { ReactPhoneModel } from "./ReactPhoneModel";
import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface NewspaperModel {
    CanDownloadLabel: boolean;
    Address: ReactUsAddressModel;
    Comment: string;
    ContactName: string;
    Email: string;
    Fax: ReactPhoneModel;
    Id: string;
    Name: string;
    Phone: ReactPhoneModel;
    PublicationDay: string;
    County: KeyAndDescriptionReactModel;
}
