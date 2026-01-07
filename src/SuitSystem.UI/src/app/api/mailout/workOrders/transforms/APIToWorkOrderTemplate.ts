import Debug from "debug";
import { WorkOrderModel } from "../../../../../TypeScript/WorkOrderModel";
import { IWorkOrder } from "../../../../../pages/Mailouts/WorkOrders/WorkOrderTemplate/interface";
import { APIToAddress } from "../../../../utilities/address/conversionUtils";
import { APIToOptionAccountsAndTaxRecords, APIToOptionIncludeExcludeOnly, APIToOptionMustMustNotMay, APIToOptionNoneRequiredExclude } from "../../../../utilities/options";
import { APIToEventItem } from "./APIToEventItem";
import { AlertType } from "../../../../interfaces/AlertType";
import { Alert } from "../../../../../TypeScript/Alert";
import { alertToast } from "../../../configuration/alertToast";
import { WorkOrderEventModel } from "../../../../../TypeScript/WorkOrderEventModel";
import { APIToTaxYearFilterType } from "../../letters/transforms/APIToILetterTemplate";
import { IPropertyType } from "../../../../../pages/Mailouts/LetterTemplates/LetterTemplate/Forms/Filters/PropertyTypes/interface";
import { APIKeyAndDescriptionToListOption } from "../../../../utilities/listOption/APIKeyAndDescriptionToListOption";
const log = Debug('api:mailouts:transformAPIToWorkOrderTemplate');

function getEventProperty(events: WorkOrderEventModel[], propertyName: string): string {
    if (!events || events.length === 0) {
        return '0';
    } else {
       const runEvent = events.find(e => e.RunType.Key.toLocaleLowerCase() === 'run');
         if (!runEvent) {
              return '0';
         }
         if (propertyName === 'PropertyCount') {
            return runEvent.PropertyCount;
         } else if (propertyName === 'LetterCount') {
            return runEvent.LetterCount;
         } else if (propertyName === 'Id') {
            return runEvent.Id;
         } else {
            return'0';
         }
    }
}

const propertiesOkayForNull = [
    "Comments"
]

export function APIToWorkOrderTemplate(api: WorkOrderModel | null): IWorkOrder {
    // validateAndAlert(api ?? {}, "Work Order", propertiesOkayForNull);
    
    if (!api) {
        const alert = {
            Type: AlertType.Danger,
            Text: 'No work order found.'
        
        } as Alert;
        alertToast(alert);
        return {
            id: '',
            jurisdictionName: '',
            jurisdictionCode: '',
            countyName: '',
            collectorName: '',
            branchOffice: APIKeyAndDescriptionToListOption(),
            fieldOffice: APIKeyAndDescriptionToListOption(),
            signingAttorney: APIKeyAndDescriptionToListOption(),
            legalAssistant: APIKeyAndDescriptionToListOption(),
            massMailContact: {
                name: '',
                contactType: '',
                phone: '',
                email: '',
                fax: '',
            },
            specialInstructions: '',
            correctionNotice: false,
            calculationMonth: '',
            calculationYear: '',
            numberOfMonths: '',
            letterDate: null,
            cutoffDate: null,
            deadlineDate: new Date(),
            taxCodeDate: new Date(),
            dateMailed: null,
            taxCodeYear: '',
            returnAddress: APIToAddress(null),
            letterheadAddress: APIToAddress(null),
            letterPhone: '',
            payName: '',
            paymentInformation: '',
            electronicPayment: '',
            inPersonPayment: '',
            specialParagraph1: '',
            specialParagraph2: '',
            // Spanish Payment Information
            letterNameSpanish: '',
            paymentInformationSpanish: '',
            electronicPaymentSpanish: '',
            payInPersonSpanish: '',
            specialParagraph1Spanish: '',
            specialParagraph2Spanish: '',
            includeSpanish: false,
            // LetterTemplateModel ITaxYearSelection
            taxYearFilterType: APIKeyAndDescriptionToListOption(),
            taxYearBegin: '',
            taxYearEnd: '',
            specificYearSelection: false,
            currentYearRequirement: APIKeyAndDescriptionToListOption(),
            priorYearRequirement: APIKeyAndDescriptionToListOption(),
            cannotHaveTaxesBefore: '',
            cannotHaveTaxesAfter: '',
            mostRecentTaxesAfter: '',
            realTaxBefore: '',
            realTaxAfter: '',
            personalTaxBefore: '',
            personalTaxAfter: '',
            oilTaxBefore: '',
            oilTaxAfter: '',
            mobileHomeTaxBefore: '',
            mobileHomeTaxAfter: '',
            otherTaxBefore: '',
            otherTaxAfter: '',
            unknownTaxBefore: '',
            unknownTaxAfter: '',
            propertyTypes: [],
            includeBankruptcyAccounts: [],
            activeSuits: APIKeyAndDescriptionToListOption(),
            judgments: APIKeyAndDescriptionToListOption(),
            halfPayType: APIKeyAndDescriptionToListOption(),
            halfPayInclude: APIKeyAndDescriptionToListOption(),
            quarterPayType: APIKeyAndDescriptionToListOption(),
            quarterPayInclude: APIKeyAndDescriptionToListOption(),
            nonDeliquentTaxRecords: ["includeNonDeliquentTaxRecords"],
            notSubjectToAttorneyFees: ["includeNotSubjectToAttorneyFees"],
            holds: [],
            filterBySubjurisdiction: APIKeyAndDescriptionToListOption(),
            subjurisdictions: [],
            requireExcludeAccountsSubjurisdictions: [],
            includeInvalidNames: false,
            letterTemplateName: '',
            returns: APIKeyAndDescriptionToListOption(),
            letterName: '',
            currentTaxYear: '',
            eventList: [],
            minimumTaxAmount: '',
            letterCode: '',
            propertyCount: '0',
            letterCount: '0',
            eventId: ''
        }
    }

    return {
        id: api.Id,
        jurisdictionName: api.Jurisdiction.Description ?? '',
        jurisdictionCode: api.Jurisdiction.Key  ?? '',
        countyName: api.County.Description,
        collectorName: api.CollectorNameAndTitle ?? '',
        branchOffice:APIKeyAndDescriptionToListOption(api.BranchOffice),
        fieldOffice: APIKeyAndDescriptionToListOption(api.FieldOffice),
        signingAttorney: APIKeyAndDescriptionToListOption(api.SigningAttorney),
        legalAssistant: APIKeyAndDescriptionToListOption(api.LegalAssistant),
        // This property is not in the API
        // status: 'Processed', // api.Status  as StatusType?? '',

        massMailContact: {
            name: api.ContactName ?? '',
            contactType: api.ContactType ?? '', 
            phone: api.ContactPhone ?? '',
            email: api.ContactEmail ?? '',
            fax: api.ContactFax ?? '',
        },

        specialInstructions: api.Instructions ?? '',

        correctionNotice: api.CorrectionNotice ?? '',
        calculationMonth: api.CalculationMonth ?? '',
        calculationYear: api.CalculationYear ?? '',
        numberOfMonths: api.NumberOfMonths ?? '',
        letterDate: api.LetterDate ? new Date(api.LetterDate) : null,
        cutoffDate: api.CutoffDate ? new Date(api.CutoffDate) : null,
        deadlineDate: api.DeadlineDate ? new Date(api.DeadlineDate) : null,
        taxCodeDate: api.TaxCodeDate ? new Date(api.TaxCodeDate) : null,
        dateMailed: api.DateMailed ? new Date(api.DateMailed) : null,
        taxCodeYear: api.TaxCodeYear ?? '',

        returnAddress: APIToAddress(api.ReturnAddress),
        letterheadAddress: APIToAddress(api.LetterheadAddress),
        letterPhone: api.LetterPhone ?? '',
       
        // Payment information
        payName: api.PayName ?? '',
        paymentInformation: api.PaymentInformation ?? '',
        electronicPayment: api.ElectronicPayment ?? '',
        inPersonPayment: api.PayInPerson ?? '',
        specialParagraph1: api.SpecialParagraph1 ?? '',
        specialParagraph2: api.SpecialParagraph2 ?? '',

        // Spanish Payment Information
        letterNameSpanish: api.LetterNameSpanish ?? '',
        paymentInformationSpanish: api.PaymentInformationSpanish ?? '',
        electronicPaymentSpanish: api.ElectronicPaymentSpanish ?? '',
        payInPersonSpanish: api.PayInPersonSpanish ?? '',
        specialParagraph1Spanish: api.SpecialParagraph1Spanish ?? '',
        specialParagraph2Spanish: api.SpecialParagraph2Spanish ?? '',

        includeSpanish: api.IncludeSpanish,
    
        // LetterTemplateModel ITaxYearSelection
        taxYearFilterType: APIKeyAndDescriptionToListOption(api.TaxYearFilterType),
        taxYearBegin: api.TaxYearBegin ?? '',
        taxYearEnd: api.TaxYearEnd ?? '',
        specificYearSelection: api.SpecificYearSelection ?? '',
        currentYearRequirement:  APIKeyAndDescriptionToListOption(api.CurrentYearRequirement),
        priorYearRequirement: APIKeyAndDescriptionToListOption(api.PriorYearRequirement),
        cannotHaveTaxesBefore: api.CannotHaveTaxesBefore ?? '',
        cannotHaveTaxesAfter: api.CannotHaveTaxesAfter ?? '',
        mostRecentTaxesAfter: api.MostRecentTaxesAfter ?? '',


        realTaxBefore: api.RealTaxBefore ?? '',
        realTaxAfter: api.RealTaxAfter ?? '',
        personalTaxBefore: api.PersonalTaxBefore ?? '',
        personalTaxAfter: api.PersonalTaxAfter ?? '',
        oilTaxBefore: api.OilTaxBefore ?? '',
        oilTaxAfter: api.OilTaxAfter ?? '',
        mobileHomeTaxBefore: api.MobileHomeTaxBefore ?? '',
        mobileHomeTaxAfter: api.MobileHomeTaxAfter ?? '',
        otherTaxBefore: api.OtherTaxBefore ?? '',
        otherTaxAfter: api.OtherTaxAfter ?? '',
        unknownTaxBefore: api.UnknownTaxBefore ?? '',
        unknownTaxAfter: api.UnknownTaxAfter ?? '',

        propertyTypes: api.PropertyTypes.map(APIKeyAndDescriptionToListOption),

        includeBankruptcyAccounts: api.IncludeBankruptcyAccounts ? ['includeBankruptcyAccounts'] : [],
        activeSuits: APIKeyAndDescriptionToListOption(api.ActiveSuits),
        judgments: APIKeyAndDescriptionToListOption(api.Judgments),

        halfPayType: APIKeyAndDescriptionToListOption(api.HalfPayType),
        halfPayInclude: APIKeyAndDescriptionToListOption(api.HalfPayInclude),
        quarterPayType: APIKeyAndDescriptionToListOption(api.QuarterPayType),
        quarterPayInclude: APIKeyAndDescriptionToListOption(api.QuarterPayInclude),
        nonDeliquentTaxRecords: api.NonDelinquentTaxRecords ? ["includeNonDeliquentTaxRecords"] : [],
        notSubjectToAttorneyFees: api.NotSubjectToAttorneyFees ? ["includeNotSubjectToAttorneyFees"] : [],

        holds: api.Holds,
        filterBySubjurisdiction: APIKeyAndDescriptionToListOption(api.FilterBySubjurisdiction),
        subjurisdictions: api.Subjurisdictions.map(APIKeyAndDescriptionToListOption),
        requireExcludeAccountsSubjurisdictions: api.RequireExcludeAccountsSubjurisdictions.map(APIKeyAndDescriptionToListOption),

        includeInvalidNames: api.IncludeInvalidNames,
        returns: APIKeyAndDescriptionToListOption(api.Returns),

        letterName: api.LetterName ?? '',
        letterTemplateName:  api.LetterTemplateName ?? '',
        currentTaxYear: api.CurrentTaxYear,
        eventList: api.Events.map(APIToEventItem),
        minimumTaxAmount: api.MinimumTaxAmount ?? '',
        letterCode: api.LetterCode ?? '',

        // The following properties come from the event history
        propertyCount: getEventProperty(api.Events, 'PropertyCount'),
        letterCount: getEventProperty(api.Events, 'LetterCount'),
        eventId: getEventProperty(api.Events, 'Id')
    }
}