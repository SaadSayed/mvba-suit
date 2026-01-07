import Debug from 'debug';
import { useState } from 'react';
import {  Textarea as FluentTextArea, makeStyles, useId } from "@fluentui/react-components";
import { Controller, useFormContext } from 'react-hook-form';
import { KeyboardKey } from '../../../app/utilities/keyPress/keyboardKey';
import { useKeyPress } from '../../../app/utilities/keyPress/useKeyDown';
import Wrapper from '../helpers/Wrapper';
import { FormWidth, IRHFComponentProps } from '../interfaces';
import useGlobalFormContext from '../../../hooks/useFormContext';
import useWindowDimensions from '../../../hooks/useWindowDimensions';
import Form from '..';
import { unionToString } from '../../../app/utilities/types/unionToString';
import React from 'react';
import { ThemeContext } from '../../../contexts/themeContext';
import { useStore } from '../../../app/stores/store';
import system from '../../../app/api/system';
const log = Debug('ReackHookForm:TextArea');

export interface TextAreaProps<T> extends IRHFComponentProps<T> {
    rows?: number;
}

function countLineBreaks(str: string) {
    return str.split('\n').length - 1;
  }

  export const MAX_VERTICAL_WIDTH_TEXTAREA = '874px';
  export const MAX_HORIZONTAL_WIDTH = '718px';
  export const MODAL_WIDTH = '525px';

  
  export const useTextAreaStyles = makeStyles({
    vertical: {
        width: '100%',
        maxWidth: MAX_VERTICAL_WIDTH_TEXTAREA,
    },
    horizontal: {
        width: '100%',
        maxWidth: MAX_HORIZONTAL_WIDTH,
    },
    modal: {
        width: MODAL_WIDTH,
    }
  });

export const calculateRows = (value: string, boxWidth: number) => {
    const lineBreaks = countLineBreaks(value);
    // 90-ish characters at large size at 1em font size
    if (boxWidth >= 650) {
        const rows = Math.ceil(value.length / 120) + lineBreaks + 1;
        // return the larger of rows or 5
        return rows > 5 ? rows : 5;
    } else  {
        const rows =  Math.ceil(value.length / 15)  + lineBreaks + 1;
        // return the larger of rows or 5
        return rows > 5 ? rows : 5;
    } 
}

export function assignClassName(isModal: boolean, verticalFormAlignment: boolean, className: Record<"vertical" | "horizontal" | "modal", string>): string {
    if(isModal) {
        return className.modal;
    }
    if(verticalFormAlignment) {
        return className.vertical;
    }
    return className.horizontal ;
}

export const TextArea = <T, >(props: TextAreaProps<T>) => {
    const { systemStore, layoutStore } = useStore();
    const [hasFocus, setFocus] = useState(false);
    const name = unionToString<T>(props.name);

    const handleFocus = () => {
        systemStore.setDisableNavigation(true);
        setFocus(true);
    };
    const handleBlur = (RHFOnBlur: () => void) => {
        systemStore.setDisableNavigation(false);
        setFocus(false);
        RHFOnBlur(); // This is the React Hook Form onBlur event.
        if (props.onBlur) props.onBlur();
    };

    const styles = useTextAreaStyles();

    const { control } = useFormContext();
    const { isModal, methods, currentValues } = useGlobalFormContext();
    const { verticalFormAlignment } = React.useContext(ThemeContext);
    const { width } = useWindowDimensions();

 
    const value = currentValues[name];
    const rows = props.rows ? props.rows : calculateRows(value, width);
    const className = assignClassName(isModal, verticalFormAlignment, styles)

    // Override the default onBlur 'tab' key press event. Or, any other key press event.
    const shouldUseCallback =
        props.onKeyPress && props.keyboardKey ? true : false;
    if (shouldUseCallback) {
        useKeyPress(
            () => {
                if (props.onKeyPress && hasFocus) {
                    log(
                        `${props.keyboardKey} key pressed for input: `,
                        props.name
                    );
                    props.onKeyPress(name);
                }
            },
            [props.keyboardKey ?? KeyboardKey.tab],
            shouldUseCallback && hasFocus
        );
    }

    const id = useId(props.id ?? name);
    return (
        <Wrapper
            label={props.label}
            name={props.name}
            id={id}
        >
            <Controller
                control={control}
                name={name}
                render={({ field: { onChange, value, onBlur, ref } }) => (
                    <FluentTextArea
                        rows={rows}
                        size={layoutStore.fontSize}
                        resize="both"
                        placeholder={props.placeholder ? props.placeholder : ''}
                   
                        disabled={props.isDisabled}
                        onChange={onChange}
                        value={value}
                        onFocus={() => handleFocus()}
                        onBlur={() => handleBlur(onBlur)}
                        className={className}
                        ref={ref}
                    />
                )}
            />
        </Wrapper>
    );
};