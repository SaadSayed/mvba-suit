import { ILetterTemplateData } from "../../../../../pages/Mailouts/LetterTemplates/LetterTemplate/interfaces"
import { Request } from "../../../../../TypeScript/LetterTemplatesController.Create.request"
import { Request as UpdateRequest } from "../../../../../TypeScript/LetterTemplatesController.Update.request"

export function transformRequest(data: ILetterTemplateData): Request {
    return {
        Name: data.Name,
        Description: data.Description,
        RenkimLetterCode: data.LetterCode,
        MaxAccounts: data.MaxAccounts,
        TaxYearFilterType: data.TaxYearFilterType ?? '', // <-- NOTE this should never happen.
        TaxYearBegin: data.TaxYearBegin ?? '',
        TaxYearEnd: data.TaxYearEnd ?? '',
        SpecificYearSelection: data.SpecificYearSelection ?? false,
        TaxCodeYear: data.TaxCodeYear, 
        TaxCodeDate: data.TaxCodeDate ? data.TaxCodeDate.toISOString() : null, 
        DeadlineDate: data.DeadlineDate ? data.DeadlineDate.toISOString() : null, 
        CalculateDeadlineDate: data.CalculateDeadlineDate,
        PriorYearRequirement: data.PriorYearRequirement ?? '',
        CurrentYearRequirement:  data.CurrentYearRequirement ?? '',
        CannotHaveTaxesBefore: data.CannotHaveTaxesBefore,
        CannotHaveTaxesAfter: data.CannotHaveTaxesAfter,
        MostRecentTaxesAfter: data.MostRecentTaxesAfter,
        RealTaxBefore: data.RealTaxBefore,
        RealTaxAfter: data.RealTaxAfter,
        PersonalTaxBefore: data.PersonalTaxBefore,
        PersonalTaxAfter: data.PersonalTaxAfter,
        OilTaxBefore: data.OilTaxBefore,
        OilTaxAfter: data.OilTaxAfter,
        MobileHomeTaxBefore: data.MobileHomeTaxBefore,
        MobileHomeTaxAfter: data.MobileHomeTaxAfter,
        OtherTaxBefore: data.OtherTaxBefore,
        OtherTaxAfter: data.OtherTaxAfter,
        UnknownTaxBefore: data.UnknownTaxBefore,
        UnknownTaxAfter: data.UnknownTaxAfter,
        PropertyTypes: data.PropertyTypes ?? [],
        IncludeBankruptcyAccounts: data.IncludeBankruptcyAccounts && data.IncludeBankruptcyAccounts.length > 0 ? true : false,
        ActiveSuits: data.ActiveSuits ?? '',
        Judgments: data.Judgments ?? '',
        HalfPayInclude: data.HalfPayInclude ?? '',
        QuarterPayInclude: data.QuarterPayInclude ?? '',
        HalfPayType: data.HalfPayType ?? '',
        QuarterPayType: data.QuarterPayType ?? '',
        NonDelinquentTaxRecords: data.NonDeliquentTaxRecords && data.NonDeliquentTaxRecords.length > 0 ? true : false,
        NotSubjectToAttorneyFees: data.NotSubjectToAttorneyFees && data.NotSubjectToAttorneyFees.length > 0 ? true : false,
        Holds: data.Holds ?? [],
        IncludeSpanish: data.IncludeSpanish ?? false,
    }
}

export function transformUpdateRequest(data: ILetterTemplateData, id: string): UpdateRequest {
    return {
        Id: id,
        ...transformRequest(data)
    }
}