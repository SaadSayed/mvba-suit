import { FILTER_DEFAULTS } from "./Forms/Filters/defaults";
import { LETTER_DEFAULTS } from "./Forms/LetterDetails/LETTER_DEFAULTS";
import { ILetterTemplate, ILetterTemplateData } from "./interfaces";
import { OptionIncludeExcludeOnly } from "../../../../app/interfaces/options";

export const DEFAULTS: ILetterTemplateData = {
    ...LETTER_DEFAULTS,
    ...FILTER_DEFAULTS,
}
// TODO Update this function to use the ILetterTemplateData interface
export function createDefaults(letter: ILetterTemplate): ILetterTemplateData {
    return {
        
            Name: letter.name,
            Description: letter.description,
            LetterCode: letter.letterCode,
            MaxAccounts: letter.maxAccounts,
            TaxYearFilterType: letter.taxYearFilterType?.value ?? '',

            TaxCodeDate: letter.taxCodeDate ?? null,
            DeadlineDate: letter.deadlineDate ?? null,
            TaxCodeYear: letter.taxCodeYear ?? '',
            CalculateDeadlineDate: letter.calculateDeadlineDate,

            // Format as 'YYYY'
            TaxYearBegin: letter.taxYearBegin,
            TaxYearEnd: letter.taxYearEnd,

            SpecificYearSelection: letter.specificYearSelection,

             // Must | Must Not | May
            PriorYearRequirement: letter.priorYearRequirement.value,
            CurrentYearRequirement: letter.currentYearRequirement.value,

            // Format as 'YYYY'
            CannotHaveTaxesBefore: letter.cannotHaveTaxesBefore,
            CannotHaveTaxesAfter: letter.cannotHaveTaxesAfter,
            MostRecentTaxesAfter: letter.mostRecentTaxesAfter,

            // Format as 'YYYY'
            RealTaxBefore: letter.realTaxBefore,
            RealTaxAfter: letter.realTaxAfter,
            PersonalTaxBefore: letter.personalTaxBefore,
            PersonalTaxAfter: letter.personalTaxAfter,
            OilTaxBefore: letter.oilTaxBefore,
            OilTaxAfter: letter.oilTaxAfter,
            MobileHomeTaxBefore: letter.mobileHomeTaxBefore,
            MobileHomeTaxAfter: letter.mobileHomeTaxAfter,
            OtherTaxBefore: letter.otherTaxBefore,
            OtherTaxAfter: letter.otherTaxAfter,
            UnknownTaxBefore: letter.unknownTaxBefore,
            UnknownTaxAfter: letter.unknownTaxAfter,

            IncludeBankruptcyAccounts: letter.includeBankruptcyAccounts,
            ActiveSuits: letter.activeSuits.value ?? OptionIncludeExcludeOnly.Include,
            Judgments:  letter.judgments.value ?? OptionIncludeExcludeOnly.Include,
        
            PropertyTypes: letter.propertyTypes.map((type) => type.value),
  
            HalfPayType: letter.halfPayType.value,
            HalfPayInclude: letter.halfPayInclude.value,
            QuarterPayType: letter.quarterPayType.value,
            QuarterPayInclude: letter.quarterPayInclude.value,
            NonDeliquentTaxRecords: letter.nonDeliquentTaxRecords,
            NotSubjectToAttorneyFees: letter.notSubjectToAttorneyFees,
            Holds: letter.holds,
            IncludeSpanish: letter.includeSpanish,
        }
        
}