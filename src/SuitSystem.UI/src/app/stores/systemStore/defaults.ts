import { Alert } from "../../../TypeScript/Alert";
import { ListModel } from "../../../TypeScript/ListsController.GetSuitTypes.response";

export const SUIT_TYPES: ListModel = {
    Values: [
        {
            Identifier: 'intervention',
            DisplayText: 'Intervention'
        },
        {
            Identifier: 'suit',
            DisplayText: 'Suit'
        },
        {
            Identifier: 'taxwarrant',
            DisplayText: 'Tax Warrant'
        }
    ],
    Alert: {
        Text: '',
        Type: ''
    } as Alert
};
