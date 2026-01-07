import Wrapper from './helpers/Wrapper';
import _ from 'lodash';
import {
    Link,
    Text,
    makeStyles,
    mergeClasses,
    shorthands,
    tokens
} from '@fluentui/react-components';
import { Controller, useFormContext } from 'react-hook-form';
import { unionToString } from '../../app/utilities/types/unionToString';
import React from 'react';
import { ThemeContext } from '../../contexts/themeContext';
import useGlobalFormContext from '../../hooks/useFormContext';
import { assignClassName, useTextAreaStyles } from './TextArea/Form';
import { DisplayText } from '../CasePanel';
import { useDisplayTextStyles } from '../CasePanel/DisplayText';
import { useStore } from '../../app/stores/store';

export interface ISpanStyles<T> {
    id?: string;
    value?: string;
    label?: string;
    name: T;
    isNotForm?: boolean;
    isLink?: boolean;
    isEmail?: boolean;
}
export const useSpanStyles = makeStyles({
    span: {
        paddingTop: '0px',
        whiteSpace: 'pre-line'
    },
    text: {
        wordWrap: 'break-word'
    },
    wapperForTextWithLabel: {
        paddingTop: '6px'
    },
    bold: {
        fontWeight: tokens.fontWeightBold
    }
});

export const IsNotFormLabel = (props: {
    label: string;
    isNotForm: boolean;
}) => {
    if (!props.isNotForm) return <></>;
    return (
        <div
            style={{
                minWidth: '125px',
                width: '125px',
                textAlign: 'right',
                paddingRight: '6px'
            }}
        >
            <DisplayText text={props.label} />
        </div>
    );
};

// Temp Fix for Span in View Mode with Label alignment issue
export function fixSpanLabelAlignment(size: 'small' | 'medium' | 'large') {
    switch (size) {
        case 'small':
            return '3px';
        case 'medium':
            return '4px';
        case 'large':
            return '5px';
        default:
            return '6px';
    }
}

export const Span = <T,>(props: ISpanStyles<T>) => {
    const { layoutStore } = useStore();
    const { control } = useFormContext();
    const { verticalFormAlignment } = React.useContext(ThemeContext);
    const name = unionToString<T>(props.name);
    const { isModal } = useGlobalFormContext();
    const spanId = props.id ? props.id : _.uniqueId('span-');
    const emailStyles = useDisplayTextStyles();

    const widthStyles = useTextAreaStyles();
    const styles = useSpanStyles();
    const widthClass = assignClassName(
        isModal,
        verticalFormAlignment,
        widthStyles
    );

    const spanStyles = mergeClasses(styles.span, widthClass);
    if (props.label && !verticalFormAlignment && !props.isNotForm) {
        return (
            <Wrapper label={props.label} name={name ?? spanId} id={spanId}>
                <Controller
                    control={control}
                    name={name}
                    render={({ field: { onChange, value, onBlur, ref } }) => (
                        <div
                            className={widthClass}
                            style={{ paddingTop: fixSpanLabelAlignment(layoutStore.fontSize) }}
                        >
                            {props.isLink || props.isEmail ? (
                                <Link
                                    target="_blank"
                                    className={emailStyles.form}
                                    href={
                                        props.isEmail
                                            ? `mailto:${value}`
                                            : value
                                    }
                                >
                                    {value}
                                </Link>
                            ) : (
                                <DisplayText text={value} isForm />
                            )}
                        </div>
                    )}
                />
            </Wrapper>
        );
    } else if (props.label && verticalFormAlignment && !props.isNotForm) {
        return (
            <>
                <div className={styles.text}>
                    <Controller
                        control={control}
                        name={name}
                        render={({
                            field: { onChange, value, onBlur, ref }
                        }) => {
                            return (
                                <>
                                    {props.isLink || props.isEmail ? (
                                        <>
                                            <DisplayText
                                                label={props.label}
                                                boldLabel
                                                isForm
                                                text={
                                                    <Link
                                                        target="_blank"
                                                        className={
                                                            emailStyles.text
                                                        }
                                                        href={
                                                            props.isEmail
                                                                ? `mailto:${value}`
                                                                : value
                                                        }
                                                    >
                                                        {value}
                                                    </Link>
                                                }
                                            />
                                        </>
                                    ) : (
                                        <>
                                            <DisplayText
                                                label={props.label}
                                                boldLabel
                                                text={value}
                                                isForm
                                            />
                                        </>
                                    )}
                                </>
                            );
                        }}
                    />
                </div>
            </>
        );
    }
    return (
        <>
            <Controller
                control={control}
                name={name}
                render={({ field: { value } }) => {
                    return (
                        <div style={{ display: 'flex' }}>              
                            <DisplayText label={props.label} boldLabel text={value} isForm />
                        </div>
                    );
                }}
            />
        </>
    );
};
