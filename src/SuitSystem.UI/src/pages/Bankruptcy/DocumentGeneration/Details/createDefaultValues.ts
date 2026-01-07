import { IBankrtuptcyDocumentDetailsFormData, IDocumentGenerationFormDefaultsConfiguration } from "./interfaces";

export const createDefaultValues = (config: IDocumentGenerationFormDefaultsConfiguration): IBankrtuptcyDocumentDetailsFormData => {
    return {
        SignDate: new Date(), // ISO string
        TaxYears: '', // 'Drop Balance With Check Letter' | 'Drop Tax Year'
        CheckNumber: '', // Drop Balance With Check Letter
        ClaimClass: '', // 'Objection to Plan Chapter 11'
        CheckAmount: '0', // number; // 'Drop Balance With Check Letter'
        SigningAttorney: config.attorneyId ?? '', // Keystring | null;
        TaxCalculationMonth: (new Date().getMonth()+1).toString(), // string | null; // Administrative Expense Claim
        TaxCalculationYear:  new Date().getFullYear().toString(), // string | null; // Administrative Expense Claim
        PlanTitle: '', //string | null;  //'Objection to Plan Chapter 11' | 'Objection to Use of Cash Collateral'
        IsAmendedProofOfClaim: false, // Proof of Claim Document Only
        IncludeAdequateProtectionLanguage: false // boolean; // 'Objection to Use of Cash Collateral'
    };
};
