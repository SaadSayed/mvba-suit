
/***
 * 
 *      SignDate: '', // ISO string 
        TaxYears: '', // 'Drop Balance With Check Letter' | 'Drop Tax Year'
        CheckNumber: '', // Drop Balance With Check Letter
        ClaimClass: '', // 'Objection to Plan Chapter 11'
        // https://github.com/mvbalaw/mvba-suit/issues/630#issuecomment-2864295221
        CheckAmount: 0, // number; // 'Drop Balance With Check Letter'
        SigningAttorney: '', // Keystring | null;
        PotentialClaimants: [],  // string[] | null; // <-- Are these potential Claimant ids? 
        Claimants:[],  //string[]; // Claimant Ids
        ClaimantTracts: [], //  string[]; // Claimant tract ids
        TaxCalculationMonth:'', // string | null; // Administrative Expense Claim 
        TaxCalculationYear: '', // string | null; // Administrative Expense Claim
        PlanTitle: '', //string | null;  //'Objection to Plan Chapter 11' | 'Objection to Use of Cash Collateral'
        IsAmendedProofOfClaim: false ,// Proof of Claim Document Only
        IncludeAdequateProtectionLanguage: false // boolean; // 'Objection to Use of Cash Collateral'
 */
import * as yup from 'yup';
import { validateCheckbox, validateDate, validateInput, validateSelect, validateYear } from '../../../../components/Form/validateSchema';
import { I } from 'vitest/dist/chunks/reporters.d.BFLkQcL6';
import { IDocumentGenerationFormDefaultsConfiguration } from './interfaces';


export const documentDetailsValidationSchema = yup.object({
    SignDate: validateDate(),
    TaxYears: validateInput(),
    CheckNumber: validateInput(),
    ClaimClass: validateInput(),
    CheckAmount: validateInput(),
    SigningAttorney: validateSelect(),
    TaxCalculationMonth: validateSelect('Tax calculation month is required'),
    TaxCalculationYear: validateYear('Tax calculation year is required'),
    PlanTitle: validateInput(),
    IsAmendedProofOfClaim: validateCheckbox(),
    IncludeAdequateProtectionLanguage: validateCheckbox(),
});