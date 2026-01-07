import { ListItem } from "../../TypeScript/ListItem";

export interface IListOptionWithId extends IListOption {
    id: string;
}

export interface IListOption<T = string> {
    value: T;
    label: string;
}

export interface IListOptionWithSelection extends IListOption {
    isSelected: boolean;
}

export function ListOptionToAPIRequest(item: IListOption[]): string[] {
    return item.map(x => x.value);
}

export function APIListItemToListOption(item: ListItem[]): IListOption[] {
    return item.map(x => ({ value: x.Identifier, label: x.DisplayText }));
}