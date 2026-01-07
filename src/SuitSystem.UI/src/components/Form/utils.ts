import Debug from 'debug';
import { isDate } from 'date-fns';
import { isValid } from 'date-fns';

import { DropDownListItemModel } from '../../TypeScript/DropDownListItemModel';
import { KeyValue } from '../../TypeScript/KeyValue';
import { ListItem } from '../../TypeScript/ListItem';
import { IListOption } from '../../app/interfaces/IListOption';

const log = Debug('components:ReactHookForm:utils');

/**
 * Maps the { (Key || Id), Value_} => { value, label}
 * disabledOption { value: string label: string}, is
 * NOTE: There is a bug where some response items have an 'Id' but no 'Key`.
 * @param KeyVaue[]
 */
export function convertKeyValueToListOption(
    options: KeyValue[]
): IListOption[] {
    // Response Objects sometimes return with no values.
    if (!options) {
        log('WARNING! no KeyValue array found. ', options);
        return [
            {
                value: '',
                label: ''
            }
        ];
    }
    return options.map((value) => {
        return {
            value: value.Key ? value.Key : `${value.Id}`,
            label: value.Value
        };
    });
}

/**
 * { Key, Value } => { value, label }
 * @param options DropDownListItemModel[]
 * @returns IlistOption[]
 */
export function convertDropDownListItemModelToListOption(
    options: DropDownListItemModel[]
): IListOption[] {
    // Response Objects sometimes return with no values.
    if (!options) {
        log('WARNING! no dropDownListItem array found. ', options);
        return [
            {
                value: '',
                label: ''
            }
        ];
    }
    return options.map((value) => {
        return {
            value: value.Key,
            label: value.Value
        };
    });
}

export function convertListItemToListOption(
    options: ListItem[]
): IListOption[] {
    if (!options) {
        log('WARNING! no ListItem array found. ', options);
        return [
            {
                value: '',
                label: ''
            }
        ];
    }
    return options.map((value) => {
        return {
            value: value.Identifier,
            label: value.DisplayText
        };
    });
}

export function setListDefault(
    dropDownListItem: DropDownListItemModel
): IListOption | null {
    if (!dropDownListItem.Value) {
        return null;
    }

    return {
        label: dropDownListItem.Value,
        value: dropDownListItem.Key
    };
}

// eslint-disable-next-line @typescript-eslint/no-explicit-any
export function isDateType(date: any): boolean {
    return isDate(date) && isValid(date);
}

// eslint-disable-next-line @typescript-eslint/no-explicit-any
export function isValidDate(date: any): boolean {
    return isDate(new Date(date)) && isValid(new Date(date));
}

// eslint-disable-next-line @typescript-eslint/no-explicit-any
export function getValidDate(date: any): Date | null {
    if (date && isDateType(date)) {
        return date;
    } else if (date && isValidDate(date)) {
        return new Date(date);
    } else {
        return null;
    }
}

/**
 * Typge Guard for IListOption
 */
// eslint-disable-next-line @typescript-eslint/no-explicit-any
export function isListOption(option: any): option is IListOption {
    return option && option.value && option.label;
}

// eslint-disable-next-line @typescript-eslint/no-explicit-any
export function isKeyValue(option: any): option is KeyValue {
    return option && option.Key && option.Value;
}

// eslint-disable-next-line @typescript-eslint/no-explicit-any
export function isListItem(option: any): option is ListItem {
    return option && option.Identifier && option.DisplayText;
}

export function listOptionTypeGaurd(
    options: IListOption[] | KeyValue[] | DropDownListItemModel[] | ListItem[]
): IListOption[] {
    if (isListOption(options[0])) {
        return options as IListOption[];
    } else if (isKeyValue(options[0])) {
        return convertKeyValueToListOption(options as KeyValue[]);
    } else if (isListItem(options[0])) {
        return convertListItemToListOption(options as ListItem[]);
    } else {
        return [];
    }
}
