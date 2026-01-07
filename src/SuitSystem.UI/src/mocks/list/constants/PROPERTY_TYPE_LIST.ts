import { Alert } from '../../../TypeScript/Alert';
import { ListModel } from '../../../TypeScript/ListsController.GetPropertyTypes.response';

export const PROPERTY_TYPE_LIST: ListModel = {
    "Values": [
        {
            "Identifier": "real",
            "DisplayText": "Real"
        },
        {
            "Identifier": "personal",
            "DisplayText": "Personal"
        },
        {
            "Identifier": "oil",
            "DisplayText": "Oil"
        },
        {
            "Identifier": "mobilehome",
            "DisplayText": "Mobile Home"
        },
        {
            "Identifier": "other",
            "DisplayText": "Other"
        },
        {
            "Identifier": "unknown",
            "DisplayText": "Unknown"
        }
    ],
    Alert: {
        Text: '',
        Type: 'success'
    } as Alert
}