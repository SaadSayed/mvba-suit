import { ListItem } from "../../../TypeScript/ListItem";
import { IListOption, IListOptionWithId } from "../../interfaces/IListOption";

export function APIListItemToIListOption(listItem: ListItem): IListOption {
    return {
        value: listItem.Identifier,
        label: listItem.DisplayText
    }
}


export function APIListItemToIListOptionWithId(listItem: ListItem): IListOptionWithId {
    return {
        id: listItem.Identifier,
        value: listItem.Identifier,
        label: listItem.DisplayText
    }
}

