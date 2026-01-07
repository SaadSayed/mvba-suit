import React from 'react';
import { FormWidth } from '../interfaces';
import { Select } from '../Select';
import { AddressProps } from './interface';
import { STATE_LIST } from '../../../app/constants/STATE_LIST';
import { useStore } from '../../../app/stores/store';

function getStateWidth(size: 'small' | 'medium' | 'large'): string {
    switch (size) {
        case 'small':
            return '100px';
        case 'large':
            return '250px';
        default:
            return '120px';
    }
}

export const State = (props: AddressProps) => {
    const { layoutStore } = useStore();
    const stateWidth = getStateWidth(layoutStore.fontSize);
    return (
        <Select
            isDisabled={props.isFetching}
            placeholder={props.isFetching ? 'Updating...' : ''}
            label={'State'}
            name={props.name ?? 'State'}
            id={props.id ?? 'State'}
            list={STATE_LIST}
            formWidth={stateWidth}
            tabIndex={props.tabIndex}
            onBlur={props.onBlur}
            onKeyPress={props.onKeyPress}
            keyboardKey={props.keyboardKey}
        />
    );
};
