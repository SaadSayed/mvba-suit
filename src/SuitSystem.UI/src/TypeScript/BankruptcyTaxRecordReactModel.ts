/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface BankruptcyTaxRecordReactModel {
    BaseTax: string;
    MaintenanceOperationsTax: string;
    InterestSinkingTax: string;
    DelinquencyDate: string;
    FeeDue: string;
    Id: string;
    Key: string;
    InterestDue: string;
    PenaltyDue: string;
    Subjurisdiction: KeyAndDescriptionReactModel;
    TaxYear: string;
    TotalDue: string;
    IsSubTotal: boolean;
    IsTotal: boolean;
    TotalDescription: string;
    IsEstimate: boolean;
}
