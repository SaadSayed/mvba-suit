import Debug from 'debug';
import { useContext, useEffect, useState } from 'react';
import { Controller, useFormContext } from 'react-hook-form';
import { Select as FluentSelect, SelectProps } from '@fluentui/react-components';
import { IListOption } from '../../../app/interfaces/IListOption';
import { KeyboardKey } from '../../../app/utilities/keyPress/keyboardKey';
import { useKeyPress } from '../../../app/utilities/keyPress/useKeyDown';
import useGobalFormContext from '../../../hooks/useFormContext';
import { FormWidth, IRHFComponentProps } from '../interfaces';
import { unionToString } from '../../../app/utilities/types/unionToString';
import { useStore } from '../../../app/stores/store';
import { assignClassName } from '../TextArea/Form';
import useGlobalFormContext from '../../../hooks/useFormContext';
import { ThemeContext } from '../../../contexts/themeContext';
import { useInputStyles } from '../TextBox/InputForm';
const log = Debug('components:ReactHookForm:DropDown');
export interface IOwnProps<T> extends IRHFComponentProps<T> {
    list: IListOption[];
}

function getSelectWidth(size: 'small' | 'medium' | 'large'): string | undefined {
    switch (size) {
        case 'small':
            return FormWidth.Small;
        case 'large':
            return  undefined;
        default:
            return FormWidth.Medium;
    }
}

export const Select = <T,>(props: IOwnProps<T>) => {
    const { layoutStore } = useStore();
    const [hasFocus, setFocus] = useState(false);
    const handleFocus = () => setFocus(true);
    const name = unionToString<T>(props.name);
    const { isModal } = useGlobalFormContext();
    const { verticalFormAlignment } = useContext(ThemeContext);
    const styles = useInputStyles();
    useEffect(() => {
        if (props.isDisabled && hasFocus) {
            setFocus(false);
        }
    }, [props.isDisabled, hasFocus]);

    const handleBlur = (RHFOnBlur: () => void) => {
        setFocus(false);
        RHFOnBlur(); // This is the React Hook Form onBlur event.
        if (props.onBlur) props.onBlur();
    };

    const { isDisabled } = useGobalFormContext();
    const { control, formState } = useFormContext();

    const id = props.id ? props.id : name.replace(/\s/gm, '-');

    // Override the default onBlur 'tab' key press event. Or, any other key press event.
    if (props.onKeyPress && props.keyboardKey) {
        useKeyPress(
            () => {
                if (props.onKeyPress && hasFocus) {
                    log(
                        `${props.keyboardKey} key pressed for input: `,
                        props.name
                    );
                    props.onKeyPress(name);
                    if (
                        props.keyboardKey === KeyboardKey.tab ||
                        props.keyboardKey === KeyboardKey.enter
                    ) {
                        setFocus(false);
                    }
                }
            },
            [props.keyboardKey ?? KeyboardKey.tab],
            props.keyboardKey && hasFocus
        );
    }
    const className = props.formWidth && layoutStore.windowDimensions.width > 1024  ? undefined: assignClassName(isModal, verticalFormAlignment, styles)
    const inlineStyle = props.formWidth ?{ 
        width: layoutStore.windowDimensions.width < 1280 ? '100%' : props.formWidth, 
        maxWidth: props.formWidth ? props.formWidth : undefined
        } 
    : undefined
    return (
        <Controller
            control={control}
            name={name}
            render={({ field: { onChange, onBlur, ref, value } }) => {
                const hasValue = value !== null && value !== undefined && value !== '';
                return <FluentSelect
                    aria-labelledby={id} // <-- Selenium TestId
                    value={hasValue ? value : 'SELECT'}
                    onChange={onChange}
                    onFocus={() => handleFocus()}
                    onBlur={() => handleBlur(onBlur)}
                    ref={ref}
                    tabIndex={props.tabIndex ?? undefined}
                    disabled={isDisabled || props.isDisabled}
                    size={layoutStore.fontSize}
                    data-testid={id}
                    className={className}
                    style={inlineStyle}
                >
                    <>
                        <option value={'SELECT'} disabled hidden>
                            {props.placeholder ?? 'Select...'}
                        </option>
                        {props.list && props.list.length > 0 ? (
                            props.list.map((option, index) => (
                                <option key={index} value={option.value}>
                                    {option.label}
                                </option>
                            ))
                        ) : (
                            <></>
                        )}
                    </>
                </FluentSelect>
            }}
        />
    );
};
