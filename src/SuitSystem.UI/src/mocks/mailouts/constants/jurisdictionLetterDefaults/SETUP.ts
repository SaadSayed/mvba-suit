import { Alert } from "../../../../TypeScript/Alert";
// update July 1, 2024
export const SETUP = {
    "Item": {
        "JurisdictionDefaultId": "L001",
        "ReturnAddressList": [
            {
                "OfficeType": "jurisdiction",
                "Address": {
                    "CareOf": null,
                    "City": "Palestine",
                    "StateKey": "tx",
                    "Street": "P.O. Drawer 1990",
                    "ZipCode": "75802",
                    "ZipPlus": "1990"
                }
            },
            {
                "OfficeType": "branchoffice",
                "Address": {
                    "CareOf": null,
                    "City": "Waco",
                    "StateKey": "tx",
                    "Street": "P.O. Box 1669",
                    "ZipCode": "76703",
                    "ZipPlus": "1669"
                }
            }
        ],
        "LetterheadAddressList": [
            {
                "OfficeType": "branchoffice",
                "Address": {
                    "CareOf": null,
                    "City": "Waco",
                    "State": {
                        "Key": "tx",
                        "Description": "Texas"
                    },
                    "Street": "P.O. Box 1669",
                    "ZipCode": "76703",
                    "ZipPlus": "1669"
                }
            },
            {
                "OfficeType": "fieldoffice",
                "Address": {
                    "CareOf": null,
                    "City": "Palestine",
                    "State": {
                        "Key": "tx",
                        "Description": "Texas"
                    },
                    "Street": "703 N. Mallard, Suite 104A",
                    "ZipCode": "75801",
                    "ZipPlus": "2923"
                }
            }
        ],
        "LetterPhoneNumberList": [
            {
                "PhoneType": "jurisdiction",
                "Phone":  "(903) 723-7423"
            },
            {
                "PhoneType": "alternate",
                "Phone":  "9037237866"
            }
        ],
        "SelectedReturnAddress": "jurisdiction",
        "SelectedLetterheadAddress": "fieldoffice",
        "SelectedLetterPhoneNumber": "jurisdiction",
        "LetterName": "County of Anderson",
        "PaymentInformation": "",
        "ElectronicPayment": "If you would like to pay by credit card, please visit www.certifiedpayments.net or call (866) 549-1010 (Bureau Code 9106177). There will be a nominal fee charged for this service.",
        "PayInPerson": "",
        "SpecialParagraph1": "**** ASSISTANCE FOR PAYMENT OF DELINQUENT PROPERTY TAXES MAY BE AVAILABLE FOR HOMEOWNERS THROUGH THE TEXAS DEPARTMENT OF HOUSING AND COMMUNITY AFFAIRS. FOR INFORMATION GO TO WWW.TEXASHOMEOWNERSASSISTANCE.COM OR CALL (833) 651-3874*****",
        "SpecialParagraph2": "***IF THIS PROPERTY IS LOCATED IN FRANKSTON ISD, CAYUGA ISD, SLOCUM ISD OR ELKHART ISD, THE AMOUNTS SHOWN DO NOT INCLUDE THOSE TAXES.***",
        "NumberOfMonths": "2",
        "MinimumTaxAmount": "5.0"
    },
    "Alert": {
        "Text": "",
        "Type": "success"
    } as Alert,
    "AsyncNotifications": []
}