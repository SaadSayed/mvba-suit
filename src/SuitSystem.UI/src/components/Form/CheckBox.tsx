import { Controller, useFormContext } from 'react-hook-form';
import Wrapper from './helpers/Wrapper';
import { IRHFComponentProps } from './interfaces';
import { Checkbox as FluentCheckbox } from '@fluentui/react-components';
import { unionToString } from '../../app/utilities/types/unionToString';
import useGlobalFormContext from '../../hooks/useFormContext';
import { DisplayText } from '../CasePanel';
import { ThemeContext } from '../../contexts/themeContext';
import React from 'react';
import { useStore } from '../../app/stores/store';
import { fixSpanLabelAlignment } from './Span';

/**
 * Checkbox Group
 * @param props checkList: IListOption[] | KeyValue[] | DropDownListItemModel[];
 * @returns
 */

interface IViewCheckboxProps<T> extends ICheckboxProps<T> {
    value: boolean | undefined;
}
const ViewCheckbox = <T,>(props: IViewCheckboxProps<T>) => {
    return (
        <DisplayText 
            label=""
            text={props.value ? 'yes' : 'no'}
            isForm
        />
    );
};

export interface ICheckboxProps<T> extends IRHFComponentProps<T> {
    hideIfTrue?: boolean;
    hideIfFalse?: boolean;
}
export const Checkbox = <T,>(props: ICheckboxProps<T>) => {
    const { layoutStore } = useStore();
    const { control } = useFormContext();
    const { isView, currentValues } = useGlobalFormContext();
    const { verticalFormAlignment } = React.useContext(ThemeContext);
    const name = unionToString<T>(props.name);
    if (currentValues && currentValues[name] === true && props.hideIfTrue && isView) {
        return <></>;
    }
    if (currentValues && currentValues[name] === false && props.hideIfFalse && isView) {
        return <></>;
    }

    if (isView && verticalFormAlignment) {
        return <DisplayText 
            label={props.label}
            boldLabel
            text={currentValues[name] === true ? 'yes' : 'no'}
            isForm
        />
    }

    return (
        <Wrapper {...props}>
            <div>
                <Controller
                    control={control}
                    name={name}
                    render={({ field: { onChange, value, ref } }) => (
                        <>
                            {isView ? (
                                <div
                                    style={{
                                        paddingTop: fixSpanLabelAlignment(
                                            layoutStore.fontSize
                                        )
                                    }}
                                >
                                    <ViewCheckbox value={value} {...props} />
                                </div>
                            ) : (
                                <FluentCheckbox
                                    name={name}
                                    onChange={onChange}
                                    checked={value}
                                    ref={ref}
                                    disabled={props.isDisabled}
                                    aria-label={props.label}
                                    size={layoutStore.fontSize === 'large' ? 'large' : 'medium'}
                                />
                            )}
                        </>
                    )}
                />
            </div>
        </Wrapper>
    );
};
