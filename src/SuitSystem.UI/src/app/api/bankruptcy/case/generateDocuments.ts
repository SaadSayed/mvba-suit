import Debug from 'debug';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { Request } from '../../../../TypeScript/BankruptcyDocumentGenerationReactController.Generate.request';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyDocumentGenerationReactController.Generate.response';
import { BankruptcyCaseAPI } from './constants';
import { DocumentTypeGenerationResultReactModel } from '../../../../TypeScript/DocumentTypeGenerationResultReactModel';
import { APIToDocumentResult } from './transforms/transforms';
import { IDocumentGenerationResult } from '../../../../pages/Bankruptcy/DocumentGeneration/Results/interfaces';
import { IBankrtuptcyDocumentDetailsFormData } from '../../../../pages/Bankruptcy/DocumentGeneration/Details/interfaces';
import { isDigits } from '../../../utilities/strings/isDigits';

const log = Debug('api:mailouts:generateSampleLetters');

export interface GenerateDocumentsRequest {
     bankruptcyCaseId: string,
    categoryId: string,
    documentIds: string[],
    details: IBankrtuptcyDocumentDetailsFormData,
    claimantIds: string[],
    tractIds: string[]
}

export const generateDocuments = async ({
    bankruptcyCaseId,
    categoryId,
    documentIds,
    details,
    claimantIds,
    tractIds
}: GenerateDocumentsRequest): Promise<IDocumentGenerationResult[]> => {
    // https://github.com/mvbalaw/mvba-suit/issues/630#issuecomment-2864190236
    const request: Request = {
        DocumentGeneration: {
            DocumentTypes: documentIds, // <-- Currently matched to ClaimTypes[]
            DocumentCategory: categoryId, // DocumentCategory Key
            EntityId: bankruptcyCaseId, // BankruptcyCaseId ?
            EntityType: 'bankruptcycase',
            Details: '' // Used only by Suits
        },

        SignDate: details.SignDate ? details.SignDate.toISOString() : '', // ISO string
        
        TaxYears: details.TaxYears, // 'Drop Balance With Check Letter' | 'Drop Tax Year'
        CheckNumber: details.CheckNumber, // Drop Balance With Check Letter
        ClaimClass: details.ClaimClass, // 'Objection to Plan Chapter 11'

        // https://github.com/mvbalaw/mvba-suit/issues/630#issuecomment-2864295221
        CheckAmount: details.CheckAmount?.length > 0 && isDigits(details.CheckAmount) ? parseFloat(details.CheckNumber) : 0, // number; // 'Drop Balance With Check Letter'
        
        SigningAttorney: details.SigningAttorney, // Keystring | null;
        PotentialClaimants: [], // string[] | null; // <-- Are these potential Claimant ids?
        Claimants: claimantIds, //string[]; // Claimant Ids
        ClaimantTracts: tractIds, //  string[]; // Claimant tract ids
       
        TaxCalculationMonth: details.TaxCalculationMonth, // string | null; // Administrative Expense Claim
        TaxCalculationYear: details.TaxCalculationYear, // string | null; // Administrative Expense Claim
        
        PlanTitle: details.PlanTitle, //string | null;  //'Objection to Plan Chapter 11' | 'Objection to Use of Cash Collateral'
        IsAmendedProofOfClaim: details.IsAmendedProofOfClaim, // Proof of Claim Document Only
        IncludeAdequateProtectionLanguage:
            details.IncludeAdequateProtectionLanguage // boolean; // 'Objection to Use of Cash Collateral'
    };
    log('request: ', request);
    try {
        const response = await postAPI(
            BankruptcyCaseAPI.GenerateDocument,
            request
        );
        const dataResponse: ReactResponseListModel<DocumentTypeGenerationResultReactModel> =
            response.data;
        return dataResponse.Items.map(APIToDocumentResult);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
