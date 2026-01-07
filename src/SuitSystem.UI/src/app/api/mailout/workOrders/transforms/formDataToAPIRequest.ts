import {
    IWorkOrder,
    IWorkOrderData
} from '../../../../../pages/Mailouts/WorkOrders/WorkOrderTemplate/interface';
import { Request as UpdateRequest } from '../../../../../TypeScript/WorkOrdersController.Update.request';
import { Request as CreateReqeust } from '../../../../../TypeScript/WorkOrdersController.Create.request';

function formDataToAPIRequest(formData: IWorkOrderData) {
    return {
        Subjurisdictions: formData.Subjurisdictions,
        LetterName: formData.LetterName,
        PayName: formData.PayName,

        // Payment Information
        PaymentInformation: formData.PaymentInformation,
        ElectronicPayment: formData.ElectronicPayment,
        PayInPerson: formData.PayInPerson,
        SpecialParagraph1: formData.SpecialParagraph1,
        SpecialParagraph2: formData.SpecialParagraph2,

        // Spanish Payment Information
        LetterNameSpanish: formData.LetterNameSpanish,
        PaymentInformationSpanish: formData.PaymentInformationSpanish,
        ElectronicPaymentSpanish: formData.ElectronicPaymentSpanish,
        PayInPersonSpanish: formData.PayInPersonSpanish,
        SpecialParagraph1Spanish: formData.SpecialParagraph1Spanish,
        SpecialParagraph2Spanish: formData.SpecialParagraph2Spanish,

        TaxYearFilterType: formData.TaxYearFilterType,
        TaxYearBegin: formData.TaxYearBegin ?? '',
        TaxYearEnd: formData.TaxYearEnd ?? '',
        SpecificYearSelection: formData.SpecificYearSelection ?? false,
        PriorYearRequirement: formData.PriorYearRequirement ?? '',
        CurrentYearRequirement: formData.CurrentYearRequirement,
        CannotHaveTaxesBefore: formData.CannotHaveTaxesBefore,
        CannotHaveTaxesAfter: formData.CannotHaveTaxesAfter,
        MostRecentTaxesAfter: formData.MostRecentTaxesAfter,
        PropertyTypes: formData.PropertyTypes ?? [],
        ActiveSuits: formData.ActiveSuits,
        Judgments: formData.Judgments,
        RealTaxBefore: formData.RealTaxBefore,
        RealTaxAfter: formData.RealTaxAfter,
        PersonalTaxBefore: formData.PersonalTaxBefore,
        PersonalTaxAfter: formData.PersonalTaxAfter,
        OilTaxBefore: formData.OilTaxBefore,
        OilTaxAfter: formData.OilTaxAfter,
        MobileHomeTaxBefore: formData.MobileHomeTaxBefore,
        MobileHomeTaxAfter: formData.MobileHomeTaxAfter,
        OtherTaxBefore: formData.OtherTaxBefore,
        OtherTaxAfter: formData.OtherTaxAfter,
        UnknownTaxBefore: formData.UnknownTaxBefore,
        UnknownTaxAfter: formData.UnknownTaxAfter,
        HalfPayType: formData.HalfPayType,
        HalfPayInclude: formData.HalfPayInclude,
        QuarterPayType: formData.QuarterPayType,
        QuarterPayInclude: formData.QuarterPayInclude,
        Holds: formData.Holds ?? [],

        ReturnAddress: {
            CareOf: formData.ReturnAddressCareOf,
            Street: formData.ReturnAddressStreet,
            City: formData.ReturnAddressCity,
            StateKey: formData.ReturnAddressState,
            ZipCode: formData.ReturnAddressZipCode,
            ZipPlus: formData.ReturnAddressZipPlus
        },
        LetterheadAddress: {
            CareOf: formData.LetterheadCareOf,
            Street: formData.LetterheadStreet,
            City: formData.LetterheadCity,
            StateKey: formData.LetterheadState,
            ZipCode: formData.LetterheadZipCode,
            ZipPlus: formData.LetterheadZipPlus
        },
        LetterPhone: formData.PhoneNumber,

        NumberOfMonths: formData.NumberOfMonths,
        IncludeBankruptcyAccounts:
            formData.IncludeBankruptcyAccounts &&
            formData.IncludeBankruptcyAccounts.length > 0
                ? true
                : false,
        NonDelinquentTaxRecords:
            formData.NonDeliquentTaxRecords &&
            formData.NonDeliquentTaxRecords.length > 0
                ? true
                : false,
        NotSubjectToAttorneyFees:
            formData.NotSubjectToAttorneyFees &&
            formData.NotSubjectToAttorneyFees.length > 0
                ? true
                : false,

        IncludeInvalidNames:
            formData.InvalidNames && formData.InvalidNames.length > 0
                ? true
                : false,

        RequireExcludeAccountsSubjurisdictions:
            formData.RequireExcludeAccountsSubjurisdictions ?? [],

        CorrectionNotice:
            formData.CorrectionNotice && formData.CorrectionNotice.length > 0
                ? true
                : false,

        LetterDate: formData.LetterDate
            ? formData.LetterDate.toISOString()
            : '',
        CutoffDate: formData.CutoffDate
            ? formData.CutoffDate.toISOString()
            : '',
        TaxCodeYear: formData.TaxCodeYear,
        DeadlineDate: formData.DeadlineDate
            ? formData.DeadlineDate.toISOString()
            : '',
        TaxCodeDate: formData.TaxCodeDate
            ? formData.TaxCodeDate.toISOString()
            : '',
        DateMailed: formData.DateMailed
            ? formData.DateMailed.toISOString()
            : '',
        CalculationMonth: formData.CalculationMonth,
        CalculationYear: formData.CalculationYear,
        Returns: formData.Returns,
        FilterBySubjurisdiction: formData.FilterBySubjurisdiction
    };
}

export function formDataToAPIUpdateRequest(
    id: string,
    formData: IWorkOrderData
): UpdateRequest {
    const data = formDataToAPIRequest(formData);
    return {
        ...data,
        Id: id,
        Comments: ''
    };
}

export function formDataToAPICreateRequest(
    jurisdictionDefaultId: string
): CreateReqeust {
    return {
        JurisdictionLetterDefaultId: jurisdictionDefaultId
    };
}
