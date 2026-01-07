/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";
import { LabelValueReactModel } from "./LabelValueReactModel";

export interface BankruptcyClaimantReactModel {
    Jurisdiction: KeyAndDescriptionReactModel;
    IsFullClaimant: boolean;
    ClientNoticeStatus: KeyAndDescriptionReactModel;
    Id: string;
    BankruptcyCaseId: string;
    BankruptcyClaimIds: string[];
    IsActive: boolean;
    CanBeDeleted: boolean;
    Summaries: LabelValueReactModel[];
}
