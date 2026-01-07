import { Alert } from '../../../../TypeScript/Alert';

// Updated December 3, 2024.
export const LETTER_TEMPLATE_3307 ={
    "Item": {
        "Id": "3307clienti",
        "IsActive": true,
        "Name": "33.07 Client I",
        "Description": "",
        "RenkimLetterCode": "3307A",
        "MaxAccounts": "75",
        "TaxYearFilterType": {
            "Key": "all",
            "Description": "all"
        },
        "TaxYearBegin": "",
        "TaxYearEnd": "",
        "SpecificYearSelection": true,
        "PriorYearRequirement": {
            "Key": "may",
            "Description": "May"
        },
        "CurrentYearRequirement": {
            "Key": "mustnot",
            "Description": "Must not"
        },
        "CannotHaveTaxesBefore": "",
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
        "IncludeBankruptcyAccounts": true,
        "ActiveSuits": {
            "Key": "include",
            "Description": "Include"
        },
        "Judgments": {
            "Key": "include",
            "Description": "Include"
        },
        "HalfPayType": {
            "Key": "taxrecords",
            "Description": "Tax Records"
        },
        "QuarterPayType": {
            "Key": "taxrecords",
            "Description": "Tax Records"
        },
        "HalfPayInclude": {
            "Key": "exclude",
            "Description": "Exclude"
        },
        "QuarterPayInclude": {
            "Key": "exclude",
            "Description": "Exclude"
        },
        "NonDelinquentTaxRecords": false,
        "NotSubjectToAttorneyFees": true,
        "Holds": [
            "Other",
            "Hardship",
            "PayoutAgreement",
            "ADLitigation",
            "HomesteadPayout",
            "Exempt"
        ],
        "DisplayOrderNumber": 2,
        "TaxCodeYear": "",
        "TaxCodeDate": "",
        "DeadlineDate": "",
        "CalculateDeadlineDate": true,
        "IncludeSpanish": false
    },
    "Alert": {
        "Text": "",
        "Type": "success"
    } as Alert,
    "AsyncNotifications": []
}