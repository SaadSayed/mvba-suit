import { IBankruptcyCase, IBankruptcyCaseFormData } from "../../interfaces";

export function getFormDefaults(caseDetails?: IBankruptcyCase): IBankruptcyCaseFormData {
    return {
        CaseNumber: caseDetails?.caseNumber ?? '',
        CourtState: caseDetails?.courtState?.value ?? '',
        CourtDistrict: caseDetails?.courtDistrict ?? '',
        CourtDivision: caseDetails?.courtDivision ?? '',
        DateFiled: caseDetails?.dateFiled ?? null,
        Chapter: caseDetails?.chapterType?.value ?? '',
        Judge: caseDetails?.judge ?? '',
        SigningAttorney: caseDetails?.signingAttorney?.value ?? '',
        AssetIndicator: caseDetails?.assetType?.value ?? '',
        ConversionDate: caseDetails?.chapterConversionDate ?? null,
        Status: caseDetails?.status?.value ?? '',
        StatusDate: caseDetails?.statusDate ?? null,
        CaseAlert: caseDetails?.caseAlert ?? ''
    }
}