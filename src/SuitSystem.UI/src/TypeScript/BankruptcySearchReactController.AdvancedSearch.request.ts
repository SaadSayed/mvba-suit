/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

export interface Request {
    ChapterTypes: string[];
    BankruptcyStatusTypes: string[];
    ActivityTypes: string[];
    Claimants: string[];
    ClaimantType: string;
    FilingDateFrom: string | null;
    FilingDateTo: string | null;
    StatusDateFrom: string | null;
    StatusDateTo: string | null;
    ActivityDateFrom: string | null;
    ActivityDateTo: string | null;
    ExcludeCasesWithNoAccounts: boolean;
    PageSize: number;
    PageNumber: number;
    AssetTypes: string[];
    SortBy: string;
    Courts: string[];
}
