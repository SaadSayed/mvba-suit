/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface PropertyAccountSearchResultReactModel {
    EnterprisePropertyAccountId: string;
    GeoNumber: string;
    OwnerKey: string;
    PropertyDescription: string;
    Address: string;
    Jurisdiction: KeyAndDescriptionReactModel;
    Subjurisdiction: KeyAndDescriptionReactModel;
    BaseTax: string;
    Holds: KeyAndDescriptionReactModel[];
    ExistingCases: KeyAndDescriptionReactModel[];
    CauseNumber: string;
    BankruptcyCaseNumber: string;
    LastWorksheet: string;
    LastUserComment: string;
    ReturnDate: string;
    YearsDue: string;
    JudgmentDate: string;
    DateFiled: string;
    LastAction: string;
    AccountNumber: string;
    OwnerName: string;
    TotalDue: string;
    DataLoadDate: string;
    DataLoadFileName: string;
}
