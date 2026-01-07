import { IWorkOrder, IWorkOrderData } from "./interface";

export function createWorkOrderTemplateDefaults(workOrder: IWorkOrder): IWorkOrderData {
    return {
        TaxYearFilterType: workOrder.taxYearFilterType.value,
        TaxYearBegin: workOrder.taxYearBegin,
        TaxYearEnd: workOrder.taxYearEnd,
        SpecificYearSelection: workOrder.specificYearSelection,
        PriorYearRequirement: workOrder.priorYearRequirement.value ,
        CurrentYearRequirement: workOrder.currentYearRequirement.value,
        CannotHaveTaxesBefore: workOrder.cannotHaveTaxesBefore,
        CannotHaveTaxesAfter: workOrder.cannotHaveTaxesAfter,
        MostRecentTaxesAfter: workOrder.mostRecentTaxesAfter,
        RealTaxBefore: workOrder.realTaxBefore,
        RealTaxAfter: workOrder.realTaxAfter,
        PersonalTaxBefore: workOrder.personalTaxBefore,
        PersonalTaxAfter: workOrder.personalTaxAfter,
        OilTaxBefore: workOrder.oilTaxBefore,
        OilTaxAfter: workOrder.oilTaxAfter,
        MobileHomeTaxBefore: workOrder.mobileHomeTaxBefore,
        MobileHomeTaxAfter: workOrder.mobileHomeTaxAfter,
        OtherTaxBefore: workOrder.otherTaxBefore,
        OtherTaxAfter: workOrder.otherTaxAfter,
        UnknownTaxBefore: workOrder.unknownTaxBefore,
        UnknownTaxAfter: workOrder.unknownTaxAfter,
        PropertyTypes: workOrder.propertyTypes.map((type) => type.value),
        IncludeBankruptcyAccounts: workOrder.includeBankruptcyAccounts,
        ActiveSuits: workOrder.activeSuits.value,
        Judgments: workOrder.judgments.value ,
        HalfPayType: workOrder.halfPayType.value,
        HalfPayInclude: workOrder.halfPayInclude.value,
        QuarterPayType: workOrder.quarterPayType.value,
        QuarterPayInclude: workOrder.quarterPayInclude.value,
        NonDeliquentTaxRecords: workOrder.nonDeliquentTaxRecords,
        NotSubjectToAttorneyFees: workOrder.notSubjectToAttorneyFees,
        Holds
        : workOrder.holds,

       // Jurisdiction: `${workOrder.jurisdictionName} (${workOrder.jurisdictionCode})`,
        BranchOffice: workOrder.branchOffice.label,
        County: workOrder.countyName,
        FieldOffice: workOrder.fieldOffice.label,
        Attorney: workOrder.signingAttorney.label,
        Collector: workOrder.collectorName,
        LegalAssistant: workOrder.legalAssistant.label,

        ContactName: workOrder.massMailContact.name,
        ContactType: workOrder.massMailContact.contactType,
        ContactPhone: workOrder.massMailContact.phone,
        ContactFax: workOrder.massMailContact.fax,
        ContactEmail: workOrder.massMailContact.email,

        Instructions: workOrder.specialInstructions,

        Jurisdiction: `${workOrder.jurisdictionName} (${workOrder.jurisdictionCode})`,
        MailoutJurisdiction: workOrder.jurisdictionName,
        LetterTemplate: workOrder.letterTemplateName,

        CorrectionNotice: workOrder.correctionNotice ? ['correctionNotice'] : [],
        CalculationMonth: workOrder.calculationMonth,
        CalculationYear: workOrder.calculationYear,
        NumberOfMonths: workOrder.numberOfMonths,
        LetterDate: workOrder.letterDate ?? null,
        CutoffDate: workOrder.cutoffDate ?? null,
        TaxCodeYear: workOrder.taxCodeYear ?? '',
        DeadlineDate: workOrder.deadlineDate ?? null,
        TaxCodeDate: workOrder.taxCodeDate ?? null,
        DateMailed: workOrder.dateMailed ?? null,
        Subjurisdictions: workOrder.subjurisdictions.map((item) => item.value),

        ReturnAddressCareOf: workOrder.returnAddress.careOf ?? '',
        ReturnAddressStreet: workOrder.returnAddress.street ?? '',
        ReturnAddressCity: workOrder.returnAddress.city ?? '',
        ReturnAddressState: workOrder.returnAddress.state?.value ?? '',
        ReturnAddressZipCode: workOrder.returnAddress.zipCode ?? '',
        ReturnAddressZipPlus: workOrder.returnAddress.zipPlus ?? '',

        LetterheadCareOf: workOrder.letterheadAddress.careOf ?? '',
        LetterheadStreet: workOrder.letterheadAddress.street ?? '',
        LetterheadCity: workOrder.letterheadAddress.city ?? '',
        LetterheadState: workOrder.letterheadAddress.state?.value ?? '',
        LetterheadZipCode: workOrder.letterheadAddress.zipCode ?? '',
        LetterheadZipPlus: workOrder.letterheadAddress.zipPlus ?? '',

        PhoneNumber: workOrder.letterPhone,
        LetterName: workOrder.letterName,

        // Payment Information
        PayName: workOrder.payName,
        PaymentInformation: workOrder.paymentInformation,
        ElectronicPayment: workOrder.electronicPayment,
        PayInPerson: workOrder.inPersonPayment,
        SpecialParagraph1: workOrder.specialParagraph1,
        SpecialParagraph2: workOrder.specialParagraph2,

        // Spanish Payment Information
        LetterNameSpanish: workOrder.letterNameSpanish,
        PaymentInformationSpanish: workOrder.paymentInformationSpanish,
        ElectronicPaymentSpanish: workOrder.electronicPaymentSpanish,
        PayInPersonSpanish: workOrder.payInPersonSpanish,
        SpecialParagraph1Spanish: workOrder.specialParagraph1Spanish,
        SpecialParagraph2Spanish: workOrder.specialParagraph2Spanish,

        FilterBySubjurisdiction: workOrder.filterBySubjurisdiction.value ,
        RequireExcludeAccountsSubjurisdictions: workOrder.requireExcludeAccountsSubjurisdictions.map((item) => item.value),
        Returns: workOrder.returns.value,
        InvalidNames: workOrder.includeInvalidNames ? ['incldue'] : []
    }
}