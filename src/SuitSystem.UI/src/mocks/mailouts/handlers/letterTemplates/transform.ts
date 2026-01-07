
import { Request } from '../../../../TypeScript/LetterTemplatesController.Create.request';
import { LetterTemplateModel } from '../../../../TypeScript/LetterTemplateModel';
import { IListOption } from '../../../../app/interfaces/IListOption';

function getMockListOption(value: string | null) {
    return {
        Key: value ?? '',
        Description: value ?? ''
    }
}

export function tranformRequestToResponse(req: Request, id=`${Math.random() * 1000}`): LetterTemplateModel {
    const letter: LetterTemplateModel = {
        // The Request property types don't match the Response property types
        Name: req.Name,
        Description: req.Description ?? "",
        RenkimLetterCode: req.RenkimLetterCode ?? "",
        MaxAccounts: req.MaxAccounts,
        TaxYearFilterType: getMockListOption(req.TaxYearFilterType),
        TaxYearBegin: req.TaxYearBegin ?? "",
        TaxYearEnd: req.TaxYearEnd ?? "",
        SpecificYearSelection: req.SpecificYearSelection,
        PriorYearRequirement: getMockListOption(req.PriorYearRequirement),
        CurrentYearRequirement: getMockListOption(req.CurrentYearRequirement),
        CannotHaveTaxesBefore: req.CannotHaveTaxesAfter ?? "",
        CannotHaveTaxesAfter: req.CannotHaveTaxesAfter ?? "",
        MostRecentTaxesAfter: req.MostRecentTaxesAfter ?? "",
        RealTaxBefore: req.RealTaxBefore ?? "",
        RealTaxAfter: req.RealTaxAfter ?? "",
        PersonalTaxBefore: req.PersonalTaxBefore ?? "",
        PersonalTaxAfter: req.PersonalTaxAfter ?? "",
        OilTaxBefore: req.OilTaxBefore ?? "",
        OilTaxAfter: req.OilTaxAfter ?? "",
        MobileHomeTaxBefore: req.MobileHomeTaxBefore ?? "",
        MobileHomeTaxAfter: req.MobileHomeTaxAfter ?? "",
        OtherTaxBefore: req.OtherTaxBefore ?? "",
        OtherTaxAfter: req.OtherTaxAfter ?? "",
        UnknownTaxBefore: req.UnknownTaxBefore ?? "",
        UnknownTaxAfter: req.UnknownTaxAfter ?? "",
        PropertyTypes: req.PropertyTypes.map(getMockListOption),
        IncludeBankruptcyAccounts: req.IncludeBankruptcyAccounts,
        ActiveSuits: getMockListOption(req.ActiveSuits),
        Judgments: getMockListOption(req.Judgments),
        HalfPayInclude: getMockListOption(req.HalfPayInclude),
        QuarterPayInclude: getMockListOption(req.QuarterPayInclude),
        HalfPayType: getMockListOption(req.HalfPayType),
        QuarterPayType: getMockListOption(req.QuarterPayType),
        NonDelinquentTaxRecords: req.NonDelinquentTaxRecords,
        NotSubjectToAttorneyFees: req.NotSubjectToAttorneyFees,
        Holds: req.Holds ?? [],
        Id: id,
        IsActive: true,
        DisplayOrderNumber: 0,
        TaxCodeYear: req.TaxCodeYear ?? "",
        TaxCodeDate: req.TaxCodeDate ?? "",
        DeadlineDate: req.DeadlineDate ?? "",
        CalculateDeadlineDate: req.CalculateDeadlineDate,
        IncludeSpanish: req.IncludeSpanish ?? false,
    }
    return letter;
}