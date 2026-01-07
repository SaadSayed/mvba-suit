/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface PenaltyAndInterestRateReactModel {
    Id: string;
    Name: string;
    CalculateFees: boolean;
    EffectiveTaxYear: string;
    InterestCalcType: KeyAndDescriptionReactModel;
    NewInterestMonthlyRate: string;
    OldInterestMonthlyRate: string;
    PenaltyMaxRate: string;
    PenaltyMonthlyRate: string;
    PenaltyRateOffset: string;
}
