/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface LegalDocumentReactModel {
    IsSuitCaseType: boolean;
    IsTaxWarrantCaseType: boolean;
    IsBankruptcyCaseType: boolean;
    BaseFileName: string;
    DocumentType: KeyAndDescriptionReactModel;
    Id: string;
    Name: string;
    Inactive: boolean;
    IsInitialFiling: boolean;
    IsSubsequentFiling: boolean;
}
