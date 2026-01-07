import React from 'react';
import { FormWidth } from './interfaces';
import { Select } from './Select';

export interface Props {
    name?: string;
    label?: string;
    placeholder?: string;
    onBlur?: () => void;
}

export const list = [
    { value: 'Mr.', label: 'Mr.' },
    { value: 'Mrs.', label: 'Mrs.' },
    { value: 'Ms.', label: 'Ms.' }
];

export const CourtesyTitle = (props: Props) => {
    return (
        <Select
            label={props.label ?? 'Courtesy Title'}
            name={props.name ?? 'CourtesyTitle'}
            list={list}
            formWidth={FormWidth.XXSmall}
            placeholder={props.placeholder ?? ''}
            onBlur={props.onBlur}
        />
    );
};
