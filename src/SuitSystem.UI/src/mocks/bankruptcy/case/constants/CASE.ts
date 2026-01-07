import { Alert } from "../../../../TypeScript/Alert";

export const CASE = {
    "Item": {
        "CourtState": {
            "Key": "tx",
            "Description": "Texas"
        },
        "CourtDistrict": "Southern",
        "CourtDivision": "Houston",
        "AssetType": {
            "Key": "asset",
            "Description": "Asset"
        },
        "ChapterType": {
            "Key": "11",
            "Description": "Chapter 11"
        },
        "Status": {
            "Key": "closed",
            "Description": "Bankruptcy Closed"
        },
        "SigningAttorney": {
            "Key": "jparsons",
            "Description": "Julie Parsons"
        },
        "CaseNumber": "20-33900",
        "ChapterConversionDate": "",
        "DateFiled": "2020-08-02T00:00:00-07:00",
        "Id": "145701560",
        "StatusDate": "2021-09-22T00:00:00-07:00",
        "CaseAlert": "Taxes pif and updated 7/23/21- AL (claims wd 7/27/21)",
        "Judge": "",
        "SuitsLastChecked": {
            "Message": "Suits last checked: 08/27/2025",
            "MessageType": "success"
        },
        "TaxesLastChecked": {
            "Message": "Taxes last checked: 05/06/2025",
            "MessageType": "danger"
        },
        "TotalAmountClaimed": {
            "HasEstimatedTaxes": false,
            "TotalAmountClaimed": "67718.16000"
        }
    },
    "Alert": {
        "Text": "",
        "Type": "success"
    } as Alert,
    "AsyncNotifications": []
}