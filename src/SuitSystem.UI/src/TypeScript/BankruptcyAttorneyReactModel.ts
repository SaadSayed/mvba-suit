/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { BankruptcyAttorneyContactReactModel } from "./BankruptcyAttorneyContactReactModel";
import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface BankruptcyAttorneyReactModel {
    ContactDetails: BankruptcyAttorneyContactReactModel;
    Id: string;
    IsProSe: boolean;
    LinkedParticipants: string[];
    ServiceType: KeyAndDescriptionReactModel;
    BankruptcyCaseId: string;
    Inactive: boolean;
}
