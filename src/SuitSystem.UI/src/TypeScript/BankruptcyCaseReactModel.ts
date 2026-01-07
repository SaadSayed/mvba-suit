/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";
import { AlertMessage } from "./AlertMessage";
import { TotalAmountClaimedReactModel } from "./TotalAmountClaimedReactModel";

export interface BankruptcyCaseReactModel {
    CourtState: KeyAndDescriptionReactModel;
    CourtDistrict: string;
    CourtDivision: string;
    AssetType: KeyAndDescriptionReactModel;
    ChapterType: KeyAndDescriptionReactModel;
    Status: KeyAndDescriptionReactModel;
    SigningAttorney: KeyAndDescriptionReactModel;
    CaseNumber: string;
    ChapterConversionDate: string;
    DateFiled: string;
    Id: string;
    StatusDate: string;
    CaseAlert: string;
    Judge: string;
    SuitsLastChecked: AlertMessage;
    TaxesLastChecked: AlertMessage;
    TotalAmountClaimed: TotalAmountClaimedReactModel;
}
