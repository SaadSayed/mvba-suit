import { useState } from 'react';
import { Controller, useFormContext } from 'react-hook-form';
import { FormWidth, IRHFComponentProps } from '../interfaces';
import { Input } from '@fluentui/react-components';
import { union } from 'lodash';
import { unionToString } from '../../../app/utilities/types/unionToString';
import { useStore } from '../../../app/stores/store';

export const formatCurrency = (str: string) => {
    if (!str) return '';
    const digits = parseFloat(str.replace(/[^0-9.]\$/g, ''));
    if (isNaN(digits)) return str;
    else if (digits % 1 ===0) {
        return new Intl.NumberFormat('en-US', {
            style: 'currency',
            currency: 'USD',
            maximumFractionDigits: 0,
            minimumFractionDigits: 0,
        }).format(digits);
    }
    else {
        return new Intl.NumberFormat('en-US', {
            style: 'currency',
            currency: 'USD',
            minimumFractionDigits: 2,
            maximumFractionDigits: 2,
        }).format(digits);
    }
};

const CurrencyInput = <T,>(props: IRHFComponentProps<T>) => {
    const { layoutStore } = useStore();
    // eslint-disable-next-line @typescript-eslint/no-unused-vars
    const [hasFocus, setFocus] = useState(false);
    const name = unionToString(props.name);
    const { control } = useFormContext();

    const handleFocus = () => setFocus(true);
    return (
        <>
            <Controller
                control={control}
                name={name}
                render={({ field: { onChange, value, onBlur, ref } }) => {
                    return (
                        <Input
                            id={props.id ? props.id : name}
                            type="text"
                            as="input"
                            placeholder={props.placeholder ? props.placeholder : ''}
                            ref={ref}
                            className={'form-control text-area'}
                            disabled={props.isDisabled}
                            onChange={onChange}
                            onBlur={onBlur}
                            value={formatCurrency(value)}
                            onFocus={handleFocus}
                            size={layoutStore.fontSize}
                            style={{
                                marginRight: '0px',
                                width: props.formWidth ?? FormWidth.XSmall,
                            }}
                        />
                    );
                }}
            />
        </>
    );
};
export default CurrencyInput;
