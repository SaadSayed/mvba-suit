import { IListOption, IListOptionWithSelection } from "../../interfaces/IListOption";

export function transformAPIToListOptionWithSelect(item: any): IListOptionWithSelection {
    return {
        label: item?.Value ?? '',
        value: item?.Key ? item.Key : item?.Id ? item.Id :'',
        isSelected: item?.Selected ? item.Selected : item?.IsSelected ? item?.IsSelected : false,
    };
}

export function getSelectedValues(options: IListOptionWithSelection[]): IListOption[] {
    return options.filter(option => option.isSelected).map(option => option);
}