import { AsYouType } from 'libphonenumber-js';
import { useState } from 'react';
import { Controller, useFormContext } from 'react-hook-form';
import { Rifm } from 'rifm';
import { removeLeadingDigits, removeNonDigits } from '../../../app/utilities/phone/conversionUtils';
import { FormWidth, IRHFComponentProps } from '../interfaces';
import {  Input } from "@fluentui/react-components";
import { unionToString } from '../../../app/utilities/types/unionToString';
import { useStore } from '../../../app/stores/store';

export interface IPhone {
    name: string;
}

const parseDigits = (str: string) => (str.match(/\d+/g) || []).join('');

const formatPhone = (str: string) => {
    const digits = parseDigits(str).substr(0, 11);
    return new AsYouType('US').input(digits);
};

const PhoneInput = <T, >(props: IRHFComponentProps<T>) => {
    const { layoutStore } = useStore();
    // eslint-disable-next-line @typescript-eslint/no-unused-vars
    const [hasFocus, setFocus] = useState(false);
    const name = unionToString(props.name);
    const {
        setValue,
        getValues,
        control,
        formState: { errors }
    } = useFormContext();

    const handleFocus = () => setFocus(true);

    // Remove the leading 1 country code if it exists.
    const handleBlur = (RHFOnBlur: () => void) => {
        const phone = getValues(name);
        const phonedigits = removeNonDigits(phone);
        if (phone.charAt(0) === '1' && phonedigits.length > 10) {
            setValue(name, removeLeadingDigits(phonedigits));
        }
        setFocus(false);
        RHFOnBlur(); // This is the React Hook Form onBlur event.
    };

    // The 'name' is the form property and the schema name used by yup.js for validation.
    const isError = typeof errors?.[`${name}`] !== 'undefined';

    return (
        <>
            <Controller
                control={control}
                name={name}
                render={({ field: { onChange, value, onBlur, ref} }) => (
                    <>
                        <Rifm
                            accept={/\d+/g}
                            // do not jump after ) until see number before
                            mask={
                                value?.length < 6 && /[^\d]+/.test(value[3])
                                    ? undefined
                                    : value?.length >= 14
                            }
                            format={formatPhone}
                            value={value}
                            onChange={onChange}
                        >
                            {({ value, onChange }) => (
                                <Input
                                    id={props.id ?? name}
                               
                                    placeholder={
                                        props.placeholder ?? ''
                                    }
                                    ref={ref}
                                    data-testid={name}
                                    className={'form-control text-area'}
                                    disabled={props.isDisabled}
                                    onChange={onChange}
                                    value={value}
                                    onBlur={() => handleBlur(onBlur)}
                                    onFocus={handleFocus}
                                    size={layoutStore.fontSize}
                                    style={{
                                        width: FormWidth.XSmall,      
                                        border: isError
                                            ? '1px solid #a94442'
                                            : ''
                                    }}
                                />
                            )}
                        </Rifm>
                    </>
                )}
            />
        </>
    );
};
export default PhoneInput;
