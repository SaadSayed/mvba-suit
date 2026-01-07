import { Alert } from '../../../TypeScript/Alert';
import { ListModel } from '../../../TypeScript/ListsController.GetHolds.response';

export const HOLDS_LIST: ListModel = {
    "Values": [
        {
            "Identifier": "ContestedCase",
            "DisplayText": "Contested Case"
        },
        {
            "Identifier": "Other",
            "DisplayText": "Other"
        },
        {
            "Identifier": "UncollectibleBPP",
            "DisplayText": "Uncollectible BPP"
        },
        {
            "Identifier": "Hardship",
            "DisplayText": "Hardship"
        },
        {
            "Identifier": "PayoutAgreement",
            "DisplayText": "Payout Agreement"
        },
        {
            "Identifier": "ADLitigation+Test",
            "DisplayText": "AD Litigation + Test"
        },
        {
            "Identifier": "Exempt",
            "DisplayText": "Exempt"
        },
        {
            "Identifier": "HomesteadPayout",
            "DisplayText": "Homestead Payout"
        },
        {
            "Identifier": "Over65Deferral",
            "DisplayText": "Over 65 Deferral"
        }
    ],
    Alert: {
        Text: '',
        Type: 'success'
    } as Alert,
}