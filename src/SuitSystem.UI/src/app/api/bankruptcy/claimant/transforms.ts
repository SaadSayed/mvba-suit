import {
    IBankruptcyClaim,
    IBankruptcyClaimant,
    IBankruptcyClaimantEvent,
    IBankruptcySummaries
} from '../../../../pages/Bankruptcy/Claimant/interfaces';
import { IJurisdiction } from '../../../../pages/Jurisdiction/interfaces';
import { BankruptcyClaimantReactModel } from '../../../../TypeScript/BankruptcyClaimantReactModel';
import { BankruptcyClaimReactModel } from '../../../../TypeScript/BankruptcyClaimReactModel';
import { BankruptcyClaimsEventHistoryReactModel } from '../../../../TypeScript/BankruptcyClaimsEventHistoryReactModel';
import { JurisdictionReactModel } from '../../../../TypeScript/JurisdictionReactModel';
import { LabelValueReactModel } from '../../../../TypeScript/LabelValueReactModel';
import { APIKeyAndDescriptionToListOption } from '../../../utilities/listOption/APIKeyAndDescriptionToListOption';

export function APIToClaim(claim: BankruptcyClaimReactModel): IBankruptcyClaim {
    return {
        id: claim.Id,
        bankruptcyPropertyAccount: APIKeyAndDescriptionToListOption(
            claim.BankruptcyPropertyAccount
        ),
        baseTax: claim.BaseTax,
        totalDue: claim.TotalDue,
        yearsDue: claim.YearsDue,
        estimatedYears: claim.EstimatedYears,
        event: APIToClaimantEvent(claim.Event)
    };
}

export function APIToClaimantEvent(
    claimantEvent: BankruptcyClaimsEventHistoryReactModel
): IBankruptcyClaimantEvent {
    return {
        id: claimantEvent.Id,
        createDate: claimantEvent.CreateDate
            ? new Date(claimantEvent.CreateDate)
            : '',
        eventDate: claimantEvent.EventDate
            ? new Date(claimantEvent.EventDate)
            : '',
        eventDescription: claimantEvent.EventDescription,
        canEditEvent: claimantEvent.CanEditEvent,
        user: APIKeyAndDescriptionToListOption(claimantEvent.User),
        referenceId: claimantEvent.ReferenceId,
        document: APIKeyAndDescriptionToListOption(claimantEvent.Document)
    };
}

export function APIToClaimantSummaries(
    summary: LabelValueReactModel
): IBankruptcySummaries {
    return {
        label: summary.Label,
        baseTax: summary.BaseTax,
        eventDate: summary.EventDate ? new Date(summary.EventDate) : '',
        totalAmountClaimed: summary.TotalAmountClaimed,
        hasEstimatedTaxes: summary.HasEstimatedTaxes
    };
}

export function APIToClaimant(
    claimant: BankruptcyClaimantReactModel
): IBankruptcyClaimant {
    return {
        id: claimant.Id,
        bankruptcyCaseId: claimant.BankruptcyCaseId,
        jurisdiction: APIKeyAndDescriptionToListOption(claimant.Jurisdiction),
        isFullClaimant: claimant.IsFullClaimant,
        clientNoticeStatus: APIKeyAndDescriptionToListOption(
            claimant.ClientNoticeStatus
        ),
        bankruptcyClaimIds: claimant.BankruptcyClaimIds,
        isActive: claimant.IsActive,
        canBeDeleted: claimant.CanBeDeleted,
        summaries: claimant.Summaries.map(APIToClaimantSummaries)
    };
}

export function APIToJurisdiction(jur: JurisdictionReactModel): IJurisdiction {
    return {
        id: jur.Id,
        contractSortName: jur.ContractSortName,
        jurisdictionCode: jur.JurisdictionCode,
        key: jur.Key,
        contractLongName: jur.ContractLongName,
        county: APIKeyAndDescriptionToListOption(jur.County),
        inactive: jur.Inactive,
        plaintiffLongName: jur.PlaintiffLongName,
        displayOrderNumber: jur.DisplayOrderNumber
    };
}
