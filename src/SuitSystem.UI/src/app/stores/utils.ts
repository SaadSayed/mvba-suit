import { Alert } from "../../TypeScript/Alert";
import { alertToast } from "../api/configuration/alertToast";
import { AlertType } from "../interfaces/AlertType";
import { arrayMove } from "../utilities/arrays/arrayMove";

export function itemIdGuard<T extends {id: string }>(item: T) {
    if (!item || !item.id || item.id === '') {
        throw new Error('Item must have an id');
    }
}


export function getNewSortOrder(fromIndex: number, toIndex: number, idList: string[]) {
    const lastIndex = idList.length - 1;
    if (fromIndex > lastIndex || toIndex > lastIndex) {
        alertToast({
            Text: 'The sort number selected is out of range.',
            Type: AlertType.Warning
        } as Alert);
        throw new Error('The sort number selected is out of range.');
    } else {
        return arrayMove<string>(idList, fromIndex, toIndex);
    }
}