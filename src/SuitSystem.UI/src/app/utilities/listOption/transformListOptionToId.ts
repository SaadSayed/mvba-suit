import { IListOption, IListOptionWithId } from "../../interfaces/IListOption";

export function transformListOptionToId(option: IListOption): IListOptionWithId {
    return {
        id: option.value,
        value: option.value,
        label: option.label
    }
}