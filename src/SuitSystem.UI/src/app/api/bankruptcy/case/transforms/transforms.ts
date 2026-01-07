import {
    IBankruptcyCase,
    IBankruptcyCaseFormData,
    IBankruptcyCreateCaseFormData,
    ICaseAlert,
    ICaseTotalClaimed
} from '../../../../../pages/Bankruptcy/CaseDetails/interfaces';
import { BankruptcyCaseReactModel } from '../../../../../TypeScript/BankruptcyCaseReactModel';
import { APIKeyAndDescriptionToListOption } from '../../../../utilities/listOption/APIKeyAndDescriptionToListOption';
import { Request as UpdateRequest } from '../../../../../TypeScript/BankruptcyCaseReactController.Update.request';
import { Request as CreateRequest } from '../../../../../TypeScript/BankruptcyCaseReactController.Create.request';
import { AlertMessage } from '../../../../../TypeScript/AlertMessage';
import { TotalAmountClaimedReactModel } from '../../../../../TypeScript/TotalAmountClaimedReactModel';
import { DocumentTypeReactModel } from '../../../../../TypeScript/DocumentTypeReactModel';
import { IDocumentType } from '../generateDocumentSetup';
import { IClaimantTract } from '../../../../../pages/Bankruptcy/DocumentGeneration/SelectClaimants/interfaces';
import { ClaimantTractReactModel } from '../../../../../TypeScript/ClaimantTractReactModel';
import { IDocumentGenerationResult } from '../../../../../pages/Bankruptcy/DocumentGeneration/Results/interfaces';
import { DocumentTypeGenerationResultReactModel } from '../../../../../TypeScript/DocumentTypeGenerationResultReactModel';
import { createId } from '../../../../stores/storage/generateId';


export function APIToCaseMessage(msg: AlertMessage): ICaseAlert {
    return {
        message: msg.Message,
        messageType: msg.MessageType
    };
}

export function APIToCaseToTotalClaimed(total: TotalAmountClaimedReactModel): ICaseTotalClaimed {
    return {
        hasEstimatedTaxes: total.HasEstimatedTaxes,
        totalAmountClaimed: total.TotalAmountClaimed
    }
}

export function APIToCase(
    caseDetails: BankruptcyCaseReactModel
): IBankruptcyCase {
    return {
        id: caseDetails.Id,
        courtState: APIKeyAndDescriptionToListOption(caseDetails.CourtState),
        courtDistrict: caseDetails.CourtDistrict,
        courtDivision: caseDetails.CourtDivision,
        assetType: APIKeyAndDescriptionToListOption(caseDetails.AssetType),
        chapterType: APIKeyAndDescriptionToListOption(caseDetails.ChapterType),
        status: APIKeyAndDescriptionToListOption(caseDetails.Status),
        signingAttorney: APIKeyAndDescriptionToListOption(caseDetails.SigningAttorney),
        caseNumber: caseDetails.CaseNumber,
        chapterConversionDate: caseDetails.ChapterConversionDate ? new Date(caseDetails.ChapterConversionDate) : null,
        dateFiled: caseDetails.DateFiled ? new Date(caseDetails.DateFiled) : null,
        statusDate: caseDetails.StatusDate ? new Date(caseDetails.StatusDate) : null,
        caseAlert: caseDetails.CaseAlert,
        judge: caseDetails.Judge,
        suitsLastChecked: APIToCaseMessage(caseDetails.SuitsLastChecked),
        taxesLastChecked: APIToCaseMessage(caseDetails.TaxesLastChecked),
        totalAmountClaimed: APIToCaseToTotalClaimed(caseDetails.TotalAmountClaimed)
    };
}

export function formDataToAPICreateRequest(data: IBankruptcyCreateCaseFormData): CreateRequest {
    return {
        CaseNumber: data.CaseNumber,
        CourtStateKey: data.CourtState,
        CourtDistrict: data.CourtDistrict,
        CourtDivision: data.CourtDivision,
        ChapterTypeKey: data.Chapter,
        DateFiled: data.DateFiled?.toISOString() ?? '',
        Judge: data.Judge,
        PacerSummary: data.PacerSummary,
    }
}

export function formDataToAPIUpdateRequest(
    data: IBankruptcyCaseFormData,
    id: string
): UpdateRequest {
    return {
        Id: id,
        CaseNumber: data.CaseNumber,
        CourtStateKey: data.CourtState,
        CourtDistrict: data.CourtDistrict,
        CourtDivision: data.CourtDivision,
        AssetTypeKey: data.AssetIndicator,
        ChapterTypeKey: data.Chapter,
        StatusKey: data.Status,
        SigningAttorneyKey: data.SigningAttorney,
        ChapterConversionDate: data.ConversionDate?.toISOString() ?? '',
        DateFiled: data.DateFiled?.toISOString() ?? '',
        StatusDate: data.StatusDate?.toISOString() ?? '',
        CaseAlert: data.CaseAlert,
        Judge: data.Judge
    };
}

export function APIToDocumentType(api: DocumentTypeReactModel): IDocumentType {
    return {
        id: api.Key,
        name: api.Name,
        categoryId: api.CategoryKey,
        displayOrder: api.DisplayOrder
    };  
}

export function APIToClaimantTract(api: ClaimantTractReactModel): IClaimantTract {
    return {
        id: api.Id,
        label: api.Label,
        caseBaseTax: api.CaseBaseTax,
        caseTotalDue: api.CaseTotalDue,
        caseYearsDue: api.CaseYearsDue,
        claimBaseTax: api.ClaimBaseTax,
        claimTotalDue: api.ClaimTotalDue,
        claimYearsDue: api.ClaimYearsDue
    };
}

export function APIToDocumentResult(api: DocumentTypeGenerationResultReactModel): IDocumentGenerationResult {
    /**
     * These items need unique Ids if they are going to be used in a table or list.
     * The API does not return unique Ids for these items, so we generate them here.
     */
    return {
        id: createId(),
        claimant: APIKeyAndDescriptionToListOption(api.Entity),
        documentType: APIKeyAndDescriptionToListOption(api.DocumentType),
        status: api.Alert,
    }
}