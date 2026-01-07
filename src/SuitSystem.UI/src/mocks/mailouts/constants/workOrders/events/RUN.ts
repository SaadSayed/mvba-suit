import { Alert } from "../../../../../TypeScript/Alert";

export const RUN = {
    "Item": {
        "CalculationYear": "2024",
        "CalculationMonth": "11",
        "CorrectionNotice": false,
        "LetterTemplate": "suit",
        "PropertyTypes": [
            {
                "Key": "real",
                "Description": "Real"
            },
            {
                "Key": "personal",
                "Description": "Personal"
            },
            {
                "Key": "oil",
                "Description": "Oil"
            },
            {
                "Key": "mobilehome",
                "Description": "Mobile Home"
            },
            {
                "Key": "other",
                "Description": "Other"
            },
            {
                "Key": "unknown",
                "Description": "Unknown"
            }
        ],
        "Returns": {
            "Key": "exclude",
            "Description": "Exclude"
        },
        "IncludeInvalidNames": false,
        "IncludeBankruptcyAccounts": false,
        "ActiveSuits": {
            "Key": "include",
            "Description": "Include"
        },
        "Judgments": {
            "Key": "include",
            "Description": "Include"
        },
        "HalfPayInclude": {
            "Key": "exclude",
            "Description": "Exclude"
        },
        "HalfPayType": {
            "Key": "accounts",
            "Description": "Accounts"
        },
        "QuarterPayInclude": {
            "Key": "exclude",
            "Description": "Exclude"
        },
        "QuarterPayType": {
            "Key": "accounts",
            "Description": "Accounts"
        },
        "Insolvent": "exclude",
        "Canceled": "exclude",
        "JurisdictionCode": "L183S3",
        "Paid": "exclude",
        "NonDelinquentTaxRecords": false,
        "NotSubjectToAttorneyFees": false,
        "RequireExcludeAccountsSubjurisdictions": [],
        "TaxAmountGreaterThan": "15.00",
        "SpecificYearSelection": false,
        "MaxAccounts": "75",
        "TaxYearFilterType": {
            "Key": "all",
            "Description": "all"
        },
        "CurrentYearRequirement": {
            "Key": "must",
            "Description": "Must"
        },
        "PriorYearRequirement": {
            "Key": "must",
            "Description": "Must"
        },
        "TaxYearBegin": "",
        "TaxYearEnd": "",
        "Subjurisdictions": [
            "L183S3_909",
            "L183S3_910",
            "L183S3_BPP",
            "L183S3_BPT"
        ],
        "Holds": [
            "ContestedCase",
            "PayoutAgreement"
        ],
        "TaxCodeDate": "",
        "LetterDate": "2024-11-14T14:29:52-06:00",
        "NumberOfMonths": "2",
        "JurisdictionName": "Panola County Tax Units",
        "RunType": "run",
        "WorkOrderNumber": "L183S3_20241112_1429",
        "Operator": "sragsdale",
        "TransactionDate": "2024-11-13T06:49:09-06:00",
        "EventTotals": [
            {
                "SubjurisdictionKey": "L183S3_909",
                "EnvelopeCount": "700",
                "LetterCount": "700",
                "PropertyCount": "3264",
                "TotalBaseTax": "281674.89",
                "TotalCalculatedTax": "876376.16",
                "EnterprisePropertyAccountIds": []
            },
            {
                "SubjurisdictionKey": "L183S3_910",
                "EnvelopeCount": "138",
                "LetterCount": "138",
                "PropertyCount": "482",
                "TotalBaseTax": "69459.78",
                "TotalCalculatedTax": "207140.50",
                "EnterprisePropertyAccountIds": []
            },
            {
                "SubjurisdictionKey": "L183S3_BPT",
                "EnvelopeCount": "3",
                "LetterCount": "3",
                "PropertyCount": "3",
                "TotalBaseTax": "110.38",
                "TotalCalculatedTax": "289.42",
                "EnterprisePropertyAccountIds": []
            },
            {
                "SubjurisdictionKey": "L183S3_BPP",
                "EnvelopeCount": "3",
                "LetterCount": "3",
                "PropertyCount": "3",
                "TotalBaseTax": "156.39",
                "TotalCalculatedTax": "499.48",
                "EnterprisePropertyAccountIds": []
            }
        ],
        "FilterBySubjurisdiction": {
            "Key": "",
            "Description": ""
        },
        "TaxCodeYear": "",
        "JurisdictionLetterDefaultId": "",
        "ReturnAddress": {
            "CareOf": "",
            "City": "Carthage",
            "State": {
                "Key": "tx",
                "Description": "Texas"
            },
            "Street": "110 S Sycamore St., Ste 211",
            "ZipCode": "75633",
            "ZipPlus": "2543"
        },
        "LetterheadAddress": {
            "CareOf": "",
            "City": "Longview",
            "State": {
                "Key": "tx",
                "Description": "Texas"
            },
            "Street": "115 Rothrock Dr.",
            "ZipCode": "75602",
            "ZipPlus": "1535"
        },
        "LetterPhone": "(903) 757-5757",
        "LetterName": "",
        "PayName": "Panola County TAC",
        "PaymentInformation": "",
        "ElectronicPayment": "",
        "PayInPerson": "",
        "SpecialParagraph1": "OUR OFFICE HAS MOVED. PLEASE NOTE OUR NEW ADDRESS: 115 ROTHROCK DR., LONGVIEW, TX 75602-1535.",
        "SpecialParagraph2": "",
        "LetterNameSpanish": "",
        "PaymentInformationSpanish": "",
        "ElectronicPaymentSpanish": "",
        "PayInPersonSpanish": "",
        "SpecialParagraph1Spanish": "",
        "SpecialParagraph2Spanish": "",
        "Comments": "",
        "PropertyCount": "3747",
        "LetterCount": "838",
        "TotalBaseTax": "351401.44",
        "TotalCalculatedTax": "732904.12",
        "DataloadEventName": "11/12/2024 : L183S34L",
        "EnvelopeCount": "838",
        "BatchKey": "",
        "PropertyAccounts": [],
        "CannotHaveTaxesBefore": "",
        "CannotHaveTaxesAfter": "",
        "MostRecentTaxesAfter": "",
        "RealTaxBefore": "",
        "RealTaxAfter": "",
        "PersonalTaxBefore": "",
        "PersonalTaxAfter": "",
        "OilTaxBefore": "",
        "OilTaxAfter": "",
        "OtherTaxBefore": "",
        "OtherTaxAfter": "",
        "UnknownTaxBefore": "",
        "UnknownTaxAfter": "",
        "MobileHomeTaxBefore": "",
        "MobileHomeTaxAfter": "",
        "CurrentYear": "2023",
        "ContactName": "Holly Gibbs      (cc Shannon Happney)",
        "ContactType": "Tax Assessor-Collector",
        "ContactPhone": "(903) 693-0340",
        "ContactFax": "",
        "ContactEmail": "Holly.gibbs@co.panola.tx.us",
        "Id": "L183S3_20241112_1429,-1713825856",
        "CutoffDate": "2024-11-11T00:00:00-06:00",
        "DeadlineDate": "2024-11-30T00:00:00-06:00",
        "CurrentTaxYear": "2023"
    },
    "Alert": {
        "Text": "",
        "Type": "success"
    } as Alert,
    "AsyncNotifications": []
}