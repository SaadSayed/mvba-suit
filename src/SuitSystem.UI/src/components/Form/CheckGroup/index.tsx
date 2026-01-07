import { Controller, useFormContext } from 'react-hook-form';

import { DropDownListItemModel } from '../../../TypeScript/DropDownListItemModel';
import { KeyValue } from '../../../TypeScript/KeyValue';
import { ListItem } from '../../../TypeScript/ListItem';
import { IListOption } from '../../../app/interfaces/IListOption';
import Wrapper from '../helpers/Wrapper';
import { FormWidth, IRHFComponentProps } from '../interfaces';
import { listOptionTypeGaurd } from '../utils';
import List from './List';
import { ChangeEvent } from 'react';
import { CheckboxOnChangeData } from '@fluentui/react-components';
import React from 'react';
import { union } from 'lodash';
import { unionToString } from '../../../app/utilities/types/unionToString';

export interface IOwnProps<T> extends IRHFComponentProps<T> {
    checkList:
        | IListOption[]
        | KeyValue[]
        | DropDownListItemModel[]
        | ListItem[];
}

/**
 * Checkbox Group
 * @param props checkList: IListOption[] | KeyValue[] | DropDownListItemModel[];
 * @returns
 */
export const CheckGroup = <T,>(props: IOwnProps<T>) => {
    const list = listOptionTypeGaurd(props.checkList);
    const { control } = useFormContext();
    const width = props.formWidth ? props.formWidth : FormWidth.XLarge;
    const name = unionToString<T>(props.name);

    const updateValues = (
        ev: ChangeEvent<HTMLInputElement>,
        data: CheckboxOnChangeData,
        values: string[]
    ): string[] => {
        const valueExists = values?.includes(ev.target.value);
        if (values && valueExists && !data.checked) {
            // remove value
            return values.filter((v) => v !== ev.target.value);
        } else if (values && !valueExists && data.checked) {
            const arr = values;
            arr.push(ev.target.value);
            return arr;
        } else {
            console.error(
                'CheckGroup updateValues: valueExists and data.checked are both false'
            );
            return values;
        }
    };

    return (
        <Wrapper {...props}>
            <Controller
                control={control}
                name={name}
                render={({ field: { onChange, value } }) => (
                    <List
                        list={list}
                        handleChange={(
                            ev: ChangeEvent<HTMLInputElement>,
                            data: CheckboxOnChangeData
                        ) => {
                            const values = updateValues(ev, data, value);

                            onChange(values);
                        }}
                        name={name}
                        values={value}
                    />
                )}
            />
        </Wrapper>
    );
};
