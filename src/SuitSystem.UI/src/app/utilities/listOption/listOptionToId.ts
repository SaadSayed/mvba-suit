import { IListOption } from "../../interfaces/IListOption";

export function listOptionToId(item: IListOption): string {
    return item.value;
}

export function listOptionArrToIdArr(items: IListOption[]): string[] {
    return items.map((item) => item.value);
}