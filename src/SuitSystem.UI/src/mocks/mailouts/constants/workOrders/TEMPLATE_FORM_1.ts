import { Alert } from '../../../../TypeScript/Alert';
import { WorkOrderModel } from '../../../../TypeScript/WorkOrderModel';

export const TEMPLATE_FORM_1 = {
    "Item": {
        "CurrentTaxYear": "2024",
        "Id": "L161C2_20250910_1619",
        "JurisdictionLetterDefaultId": "L161C2_milddetail",
        "ReturnAddress": {
            "CareOf": "c/o McCreary Law Firm",
            "City": "Waco",
            "State": {
                "Key": "tx",
                "Description": "Texas"
            },
            "Street": "P.O. Box 1669",
            "ZipCode": "76703",
            "ZipPlus": "1669"
        },
        "LetterheadAddress": {
            "CareOf": "",
            "City": "Waco",
            "State": {
                "Key": "tx",
                "Description": "Texas"
            },
            "Street": "P.O. Box 1669",
            "ZipCode": "76703",
            "ZipPlus": "1669"
        },
        "LetterPhone": "(254) 756-7755",
        "LetterName": "",
        "LetterTemplateName": "Mild Detail",
        "PayName": "McLennan County Tax Office",
        "PaymentInformation": "",
        "ElectronicPayment": "",
        "PayInPerson": "Bring check or money order made payable to McLennan County Tax Office to McCreary Law Firm, 900 Austin Ave., Suite 900, Waco, 76701.",
        "SpecialParagraph1": "",
        "SpecialParagraph2": "",
        "LetterNameSpanish": "",
        "PaymentInformationSpanish": "",
        "ElectronicPaymentSpanish": "",
        "PayInPersonSpanish": "",
        "SpecialParagraph1Spanish": "",
        "SpecialParagraph2Spanish": "",
        "MinimumTaxAmount": "100.0",
        "MaxAccounts": "75",
        "TaxYearFilterType": {
            "Key": "all",
            "Description": "all"
        },
        "TaxYearBegin": "",
        "TaxYearEnd": "",
        "SpecificYearSelection": false,
        "PriorYearRequirement": {
            "Key": "must",
            "Description": "Must"
        },
        "CurrentYearRequirement": {
            "Key": "must",
            "Description": "Must"
        },
        "CannotHaveTaxesBefore": "2021",
        "CannotHaveTaxesAfter": "",
        "MostRecentTaxesAfter": "",
        "RealTaxBefore": "",
        "RealTaxAfter": "",
        "PersonalTaxBefore": "",
        "PersonalTaxAfter": "",
        "OilTaxBefore": "",
        "OilTaxAfter": "",
        "MobileHomeTaxBefore": "",
        "MobileHomeTaxAfter": "",
        "OtherTaxBefore": "",
        "OtherTaxAfter": "",
        "UnknownTaxBefore": "",
        "UnknownTaxAfter": "",
        "HalfPayType": {
            "Key": "taxrecords",
            "Description": "Tax Records"
        },
        "Judgments": {
            "Key": "include",
            "Description": "Include"
        },
        "HalfPayInclude": {
            "Key": "exclude",
            "Description": "Exclude"
        },
        "QuarterPayType": {
            "Key": "accounts",
            "Description": "Accounts"
        },
        "QuarterPayInclude": {
            "Key": "exclude",
            "Description": "Exclude"
        },
        "NonDelinquentTaxRecords": false,
        "NotSubjectToAttorneyFees": false,
        "Holds": [
            "ContestedCase",
            "PayoutAgreement"
        ],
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
        "IncludeBankruptcyAccounts": false,
        "ActiveSuits": {
            "Key": "include",
            "Description": "Include"
        },
        "Subjurisdictions": [
            {
                "Key": "L161C2_102",
                "Description": "Lacy-Lakeview, City of"
            },
            {
                "Key": "L161C2_104",
                "Description": "McGregor, City of"
            },
            {
                "Key": "L161C2_105",
                "Description": "Moody, City of"
            },
            {
                "Key": "L161C2_109",
                "Description": "Waco, City of"
            },
            {
                "Key": "L161C2_115",
                "Description": "Lorena, City of"
            },
            {
                "Key": "L161C2_117",
                "Description": "Bruceville-Eddy, City of"
            },
            {
                "Key": "L161C2_120",
                "Description": "Hallsburg, City of"
            },
            {
                "Key": "L161C2_121",
                "Description": "Golinda, City of"
            },
            {
                "Key": "L161C2_903",
                "Description": "Midway I. S. D."
            },
            {
                "Key": "L161C2_906",
                "Description": "La Vega I. S. D."
            },
            {
                "Key": "L161C2_909",
                "Description": "McGregor I. S. D."
            },
            {
                "Key": "L161C2_914",
                "Description": "Waco I. S. D."
            },
            {
                "Key": "L161C2_921",
                "Description": "Connally I. S. D."
            },
            {
                "Key": "L161C2_923",
                "Description": "Bosqueville I. S. D."
            },
            {
                "Key": "L161C2_924",
                "Description": "Hallsburg I. S. D."
            },
            {
                "Key": "L161C2_CED",
                "Description": "McLennan CED"
            },
            {
                "Key": "L161C2_PI1",
                "Description": "PID#1"
            },
            {
                "Key": "L161C2_PI2",
                "Description": "Waco PID#2"
            },
            {
                "Key": "L161C2_PIM",
                "Description": "McGregor PID #1"
            }
        ],
        "CorrectionNotice": false,
        "CalculationMonth": "9",
        "CalculationYear": "2025",
        "NumberOfMonths": "2",
        "LetterDate": "2025-09-12T14:19:49-07:00",
        "CutoffDate": "2025-09-01T22:00:00-07:00",
        "DeadlineDate": "2025-09-29T22:00:00-07:00",
        "TaxCodeDate": "",
        "TaxCodeYear": "",
        "Returns": {
            "Key": "exclude",
            "Description": "Exclude"
        },
        "IncludeInvalidNames": false,
        "FilterBySubjurisdiction": {
            "Key": "none",
            "Description": "None"
        },
        "RequireExcludeAccountsSubjurisdictions": [],
        "UpdateCompleteDate": "",
        "JobCompleteDate": "",
        "Jurisdiction": {
            "Key": "L161C2",
            "Description": "Waco, City et al"
        },
        "County": {
            "Key": "McLennan",
            "Description": "McLennan"
        },
        "CollectorNameAndTitle": "Randy H. Riggs, Tax Assessor-Collector",
        "BranchOffice": {
            "Key": "Waco",
            "Description": "Waco"
        },
        "FieldOffice": {
            "Key": "",
            "Description": ""
        },
        "SigningAttorney": {
            "Key": "cbuchanan",
            "Description": "Connor Buchanan"
        },
        "LegalAssistant": {
            "Key": "wshepherd",
            "Description": "Wendy Shepherd"
        },
        "Instructions": "ALWAYS run export & flag exempt accounts:  City of Lacy, City of McGregor, City of Waco, Lavega ISD, McLennan County, State of Texas",
        "Comments": "",
        "TaxAmountGreaterThan": "5.00",
        "HasFiles": true,
        "ContactEmail": "wendy.shepherd@mvbalaw.com",
        "ContactFax": "(254) 756-0333",
        "ContactName": "Wendy Shepherd",
        "ContactPhone": "(254) 756-7755",
        "ContactType": "Legal Assistant - Waco",
        "Events": [
            {
                "PropertyCount": "2907",
                "LetterCount": "2539",
                "RunType": {
                    "Key": "run",
                    "Description": "Run"
                },
                "TransactionDate": "2025-09-10T14:24:21-07:00",
                "DataLoadEventName": "09/03/2025 : L161C25I",
                "TotalBaseTax": "4966939.88",
                "TotalCalculatedTax": "7414036.29",
                "Id": "L161C2_20250910_1619,1614835642",
                "EnvelopeCount": "2539"
            }
        ],
        "EventComments": [],
        "LetterCode": "Mild",
        "DateMailed": "",
        "IncludeSpanish": false
    },
    "Alert": {
        "Text": "",
        "Type": "success"
    } as Alert,
    "AsyncNotifications": []
}