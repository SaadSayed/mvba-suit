import { Alert } from '../../../TypeScript/Alert';
import { ReactResponseListModel } from '../../../TypeScript/HoldsController.List.response';
import { ListItem } from '../../../TypeScript/ListItem';

// Updated June 10, 2024
export const HOLDS_LIST: ReactResponseListModel<ListItem> = {
    "Items": [
        {
            "Identifier": "ADLitigation+Test",
            "DisplayText": "AD Litigation + Test"
        },
        {
            "Identifier": "Bankruptcy",
            "DisplayText": "Bankruptcy"
        },
        {
            "Identifier": "Cause",
            "DisplayText": "Cause"
        },
        {
            "Identifier": "ContestedCase",
            "DisplayText": "Contested Case"
        },
        {
            "Identifier": "Exempt",
            "DisplayText": "Exempt"
        },
        {
            "Identifier": "HalfPayment",
            "DisplayText": "Half Payment"
        },
        {
            "Identifier": "Hardship",
            "DisplayText": "Hardship"
        },
        {
            "Identifier": "HomesteadPayout",
            "DisplayText": "Homestead Payout"
        },
        {
            "Identifier": "Judgment",
            "DisplayText": "Judgment"
        },
        {
            "Identifier": "Other",
            "DisplayText": "Other"
        },
        {
            "Identifier": "Over65Deferral",
            "DisplayText": "Over 65 Deferral"
        },
        {
            "Identifier": "PayoutAgreement",
            "DisplayText": "Payout Agreement"
        },
        {
            "Identifier": "QuarterPayment",
            "DisplayText": "Quarter Payment"
        },
        {
            "Identifier": "Return",
            "DisplayText": "Return"
        },
        {
            "Identifier": "TrustProperty",
            "DisplayText": "Trust Property"
        },
        {
            "Identifier": "UncollectibleBPP",
            "DisplayText": "Uncollectible BPP"
        },
        {
            "Identifier": "WorkInProgress",
            "DisplayText": "Work In Progress"
        }
    ],
    "Alert": {
        "Text": "",
        "Type": ""
    } as Alert,
  "AsyncNotifications": []
}