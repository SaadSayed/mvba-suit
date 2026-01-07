import { IListOption } from '../../../app/interfaces/IListOption';
import { validationSchema } from './Edit/forms/validation';
import * as yup from 'yup';

export interface IBankruptcyClaim {
    id: string;
    bankruptcyPropertyAccount: IListOption;
    baseTax: string;
    totalDue: string;
    yearsDue: string;
    estimatedYears: string;
    event: IBankruptcyClaimantEvent;
}

export interface IBankruptcySummaries {
    label: string;
    baseTax: string;
    eventDate: Date | string;
    totalAmountClaimed: string;
    hasEstimatedTaxes: boolean;
}

export interface IBankruptcyClaimantEvent {
    id: string;
    createDate: Date | string;
    eventDate: Date | string;
    eventDescription: string;
    canEditEvent: boolean;
    user: IListOption;
    referenceId: string;
    document: IListOption;
}

export interface IBankruptcyClaimant {
    id: string;
    bankruptcyCaseId: string;
    jurisdiction: IListOption;
    isFullClaimant: boolean;
    clientNoticeStatus: IListOption;
    bankruptcyClaimIds: string[];
    isActive?: boolean;
    canBeDeleted?: boolean;
    summaries: IBankruptcySummaries[];
}

export type IBankruptcyClaimantFormData = yup.Asserts<typeof validationSchema>;
export type IBankruptcyClaimantFormNames = keyof IBankruptcyClaimantFormData;