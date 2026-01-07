/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface LetterTemplateModel {
    Id: string;
    IsActive: boolean;
    Name: string;
    Description: string;
    RenkimLetterCode: string;
    MaxAccounts: string;
    TaxYearFilterType: KeyAndDescriptionReactModel | null;
    TaxYearBegin: string | null;
    TaxYearEnd: string | null;
    SpecificYearSelection: boolean;
    PriorYearRequirement: KeyAndDescriptionReactModel | null;
    CurrentYearRequirement: KeyAndDescriptionReactModel | null;
    CannotHaveTaxesBefore: string | null;
    CannotHaveTaxesAfter: string | null;
    MostRecentTaxesAfter: string | null;
    RealTaxBefore: string | null;
    RealTaxAfter: string | null;
    PersonalTaxBefore: string | null;
    PersonalTaxAfter: string | null;
    OilTaxBefore: string | null;
    OilTaxAfter: string | null;
    MobileHomeTaxBefore: string | null;
    MobileHomeTaxAfter: string | null;
    OtherTaxBefore: string | null;
    OtherTaxAfter: string | null;
    UnknownTaxBefore: string | null;
    UnknownTaxAfter: string | null;
    PropertyTypes: KeyAndDescriptionReactModel[];
    IncludeBankruptcyAccounts: boolean;
    ActiveSuits: KeyAndDescriptionReactModel;
    Judgments: KeyAndDescriptionReactModel;
    HalfPayType: KeyAndDescriptionReactModel;
    QuarterPayType: KeyAndDescriptionReactModel;
    HalfPayInclude: KeyAndDescriptionReactModel;
    QuarterPayInclude: KeyAndDescriptionReactModel;
    NonDelinquentTaxRecords: boolean;
    NotSubjectToAttorneyFees: boolean;
    Holds: string[];
    DisplayOrderNumber: number;
    TaxCodeYear: string | null;
    TaxCodeDate: string | null;
    DeadlineDate: string | null;
    CalculateDeadlineDate: boolean;
    IncludeSpanish: boolean;
}
