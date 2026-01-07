import { ListModel } from "../../../TypeScript/ListModel";
import Debug from 'debug';
import { alertToast } from "../configuration/alertToast";
import { Alert } from "../../../TypeScript/Alert";
import { ListItem } from "../../../TypeScript/ListItem";
const log = Debug('api:lists');

export function isValidList(api: ListModel) {
    if (!api.Values) {
        log("Error loading property types list. Response: ", api)
        alertToast({
            Text: 'Error loading property types list',
            Type: 'error'
        } as Alert)
        return false;
    }
    return true;
}

export function isValidListItems(api: ListItem[]) {
    if (!api || api.length === 0 || !api[0]?.Identifier) {
        log("Error loading list items. Response: ", api)
        alertToast({
            Text: 'Error loading list items',
            Type: 'error'
        } as Alert)
        return false;
    }
    return true;
}
