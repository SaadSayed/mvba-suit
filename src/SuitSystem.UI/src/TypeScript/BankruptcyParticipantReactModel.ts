/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { ReactUsAddressModel } from "./ReactUsAddressModel";
import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";
import { ReactPhoneModel } from "./ReactPhoneModel";

export interface BankruptcyParticipantReactModel {
    Id: string;
    BankruptcyCaseId: string;
    Name: string;
    Ssn: string;
    CorporateTaxId: string;
    Email: string;
    AKAs: string[];
    FKAs: string[];
    IsProSe: boolean;
    Address: ReactUsAddressModel;
    ParticipantType: KeyAndDescriptionReactModel;
    ServiceType: KeyAndDescriptionReactModel;
    LinkedAttorneys: string[];
    Fax: ReactPhoneModel;
    Phone: ReactPhoneModel;
}
