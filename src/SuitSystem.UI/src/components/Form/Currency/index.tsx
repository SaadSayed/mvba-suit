import React from 'react';
import { IRHFComponentProps } from '../interfaces';
import Wrapper from '../helpers/Wrapper';
import { FormWidth } from '../interfaces';
import CurrencyInput from './CurrencyInput';

export const Currency = <T, >(props: IRHFComponentProps<T>) => {

    return (
        <Wrapper {...props}>
            <CurrencyInput<T> {...props} />
        </Wrapper>
    );
};
