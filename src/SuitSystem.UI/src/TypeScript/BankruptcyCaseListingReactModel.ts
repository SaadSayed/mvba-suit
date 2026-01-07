/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";
import { BankruptcyCaseListingClaimDetailReact } from "./BankruptcyCaseListingClaimDetailReact";
import { BankruptcyCaseListingObjectionDetailReact } from "./BankruptcyCaseListingObjectionDetailReact";

export interface BankruptcyCaseListingReactModel {
    BaseTax: string;
    TotalDue: string;
    TotalClaimed: string;
    DateFiled: string;
    CaseNumber: string;
    Id: string;
    CaseStatus: KeyAndDescriptionReactModel;
    CaseStatusDate: string;
    Court: string;
    DateCreated: string;
    Claimants: string[];
    Debtors: string[];
    ChapterType: string;
    Claims: BankruptcyCaseListingClaimDetailReact[];
    Objections: BankruptcyCaseListingObjectionDetailReact[];
    CaseAlert: string;
}
