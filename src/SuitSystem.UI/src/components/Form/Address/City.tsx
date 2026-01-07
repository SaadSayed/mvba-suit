import React from 'react';
import { FormWidth } from '../interfaces';
import { TextBox } from '../TextBox';
import { AddressProps } from './interface';
import { useStore } from '../../../app/stores/store';

export const City = (props: AddressProps) => {
    const { layoutStore } = useStore();
    const cityWidth = layoutStore.fontSize === 'large' ? undefined : FormWidth.Medium;
    return (
        <TextBox
            isDisabled={props.isFetching}
            placeholder={props.isFetching ? 'Updating...' : ''}
            label={'City'}
            formWidth={cityWidth}
            name={props.name ?? 'City'}
            id={props.id ?? 'City'}
            tabIndex={props.tabIndex}
            onBlur={props.onBlur}
            onKeyPress={props.onKeyPress}
            keyboardKey={props.keyboardKey}
        />
    );
};
