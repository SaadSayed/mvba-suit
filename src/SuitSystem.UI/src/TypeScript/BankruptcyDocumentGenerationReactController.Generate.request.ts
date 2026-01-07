/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { DocumentGenerationRequestComponentModel } from "./DocumentGenerationRequestComponentModel";

export interface Request {
    DocumentGeneration: DocumentGenerationRequestComponentModel;
    SignDate: string | null;
    TaxYears: string | null;
    CheckNumber: string | null;
    ClaimClass: string | null;
    CheckAmount: number;
    SigningAttorney: string | null;
    PotentialClaimants: string[] | null;
    Claimants: string[];
    ClaimantTracts: string[];
    TaxCalculationMonth: string | null;
    TaxCalculationYear: string | null;
    PlanTitle: string | null;
    IsAmendedProofOfClaim: boolean;
    IncludeAdequateProtectionLanguage: boolean;
}
