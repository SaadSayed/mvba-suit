/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";
import { BankruptcyClaimsEventHistoryReactModel } from "./BankruptcyClaimsEventHistoryReactModel";

export interface BankruptcyClaimReactModel {
    BaseTax: string;
    TotalDue: string;
    YearsDue: string;
    EstimatedYears: string;
    BankruptcyPropertyAccount: KeyAndDescriptionReactModel;
    Id: string;
    Event: BankruptcyClaimsEventHistoryReactModel;
}
