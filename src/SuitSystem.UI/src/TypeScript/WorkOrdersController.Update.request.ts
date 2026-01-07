/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestUsAddressModel } from "./RequestUsAddressModel";

export interface Request {
    TaxCodeDate: string | null;
    PropertyTypes: string[];
    IncludeBankruptcyAccounts: boolean;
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
    Returns: string;
    IncludeInvalidNames: boolean;
    NotSubjectToAttorneyFees: boolean;
    Holds: string[];
    ReturnAddress: RequestUsAddressModel;
    LetterheadAddress: RequestUsAddressModel;
    LetterPhone: string;
    CorrectionNotice: boolean;
    Id: string;
    Comments: string | null;
    FilterBySubjurisdiction: string;
    RequireExcludeAccountsSubjurisdictions: string[];
    HalfPayType: string;
    HalfPayInclude: string;
    QuarterPayType: string;
    NonDelinquentTaxRecords: boolean;
    QuarterPayInclude: string;
    ActiveSuits: string;
    Judgments: string;
    TaxCodeYear: string | null;
    CalculationMonth: string;
    CalculationYear: string;
    DeadlineDate: string | null;
    CutoffDate: string | null;
    LetterDate: string | null;
    Subjurisdictions: string[];
    NumberOfMonths: string;
    LetterName: string | null;
    PayName: string;
    PaymentInformation: string | null;
    ElectronicPayment: string | null;
    PayInPerson: string | null;
    SpecialParagraph1: string | null;
    SpecialParagraph2: string | null;
    LetterNameSpanish: string | null;
    PaymentInformationSpanish: string | null;
    ElectronicPaymentSpanish: string | null;
    PayInPersonSpanish: string | null;
    SpecialParagraph1Spanish: string | null;
    SpecialParagraph2Spanish: string | null;
    DateMailed: string | null;
}
