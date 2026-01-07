import { Alert } from "../../../../TypeScript/Alert";

// Updated 4/21/2025
export const COPLAINTIFF ={
    "Item": {
        "AmountTypes": [
            {
                "Id": "217186970",
                "Description": "Municipal Lien Test",
                "CoPlaintiffId": "217184968",
                "Inactive": true,
                "Fee": "3.80000"
            },
            {
                "Id": "221803582",
                "Description": "Big Fee",
                "CoPlaintiffId": "217184968",
                "Inactive": false,
                "Fee": "5.25000"
            },
            {
                "Id": "221809588",
                "Description": "A new Fee",
                "CoPlaintiffId": "217184968",
                "Inactive": false,
                "Fee": "2.40000"
            }
        ],
        "ContactPersonTitle": "",
        "IncludeInJudgment": true,
        "IncludeInLetters": true,
        "IncludeInPetition": true,
        "JudgmentLanguage": "THE COURT FINDS that from the evidence and pleadings the Plaintiff, municipal corporation, (“City”) has valid and existing liens in the amounts listed above as \"Municipal Liens\" on the above described property by virtue of liens filed with the County Clerk of the County, that the debts secured by such liens are valid and unpaid, and that said liens are subordinate to the lien of the taxing units whose taxes are set out above. The Court further finds that the sums listed above are owed on such debt; IT IS FURTHER ORDERED, ADJUDGED AND DECREED that the City shall recover from the proceeds recovered from the sale of the Property(s), after payment of all costs of court and delinquent taxes, penalties and interest due the taxing units, the amount due the City for the unpaid Municipal Lien(s) listed above;",
        "PetitionLanguage": "The Plaintiff, municipal corporation, (“City”) by virtue of ordinances of the City has levied assessments in the amount listed above as “Municipal Lien(s)” for street improvements and/or for expenses incurred for the clearing of all weeds, grass, brush, rubbish, and structures from the subject Property(s). That all proceedings with reference to making such improvements or incurring such expenses have been regularly had in compliance with the law and that all prerequisites to the fixing of the assessment lien on said Property(s) and claim of personal liability have been performed and the assessment is regular, valid, and enforceable, as a personal liability against the owner of said premises, and a valid lien upon said Property(s). City now has and asserts its lien on each tract of real property described and mentioned in Plaintiff’s Petition to secure the payment of all assessments and interest due thereon, all of said liens having been recorded in the Deed Records of County where the property is located.",
        "ScheduleDisplay": {
            "Key": "tract",
            "Description": "Show on Tract and Total"
        },
        "CanDownloadLabel": true,
        "Id": "217184968",
        "Address": {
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
        "Name": "City of Bruceville-Eddy - Municipal Liens",
        "ContactPersonName": "",
        "CoPlaintiffType": {
            "Identifier": "1",
            "DisplayText": "Municipality"
        },
        "CountyIds": [
            "McLennan"
        ]
    },
    "Alert": {
        "Text": "",
        "Type": "success"
    } as Alert,
    "AsyncNotifications": []
}