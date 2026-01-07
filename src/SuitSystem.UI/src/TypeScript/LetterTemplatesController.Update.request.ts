/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

export interface Request {
    Name: string;
    Description: string | null;
    IncludeSpanish: boolean;
    RenkimLetterCode: string;
    TaxCodeYear: string | null;
    TaxCodeDate: string | null;
    DeadlineDate: string | null;
    CalculateDeadlineDate: boolean;
    MaxAccounts: string;
    TaxYearFilterType: string | null;
    TaxYearBegin: string | null;
    TaxYearEnd: string | null;
    SpecificYearSelection: boolean;
    PriorYearRequirement: string | null;
    CurrentYearRequirement: string | null;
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
    PropertyTypes: string[];
    IncludeBankruptcyAccounts: boolean;
    ActiveSuits: string;
    Judgments: string;
    HalfPayInclude: string;
    QuarterPayInclude: string;
    HalfPayType: string;
    QuarterPayType: string;
    NonDelinquentTaxRecords: boolean;
    NotSubjectToAttorneyFees: boolean;
    Holds: string[] | null;
    Id: string;
}
