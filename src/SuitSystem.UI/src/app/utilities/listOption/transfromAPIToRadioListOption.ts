import { IListOptionWithSelection } from "../../interfaces/IListOption";
import { IRadioListOption } from "../../interfaces/IRadioListOption";

export function transformAPIToRadioListOptiont(item: any): IRadioListOption {
    return {
        label: item?.Value ?? '',
        value: item?.Key ?? '',
        header: item?.Header ?? '',
    };
}