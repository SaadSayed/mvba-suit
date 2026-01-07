import Debug from 'debug';
import { useEffect, useState } from 'react';
import { Controller, useFormContext } from 'react-hook-form';
import { KeyboardKey } from '../../../app/utilities/keyPress/keyboardKey';
import { useKeyPress } from '../../../app/utilities/keyPress/useKeyDown';
import { FormWidth, IRHFComponentProps } from '../interfaces';
import {  Input, makeStyles, useId, mergeClasses } from "@fluentui/react-components";
import useGlobalFormContext from '../../../hooks/useFormContext';
import { unionToString } from '../../../app/utilities/types/unionToString';
import { assignClassName, MODAL_WIDTH } from '../TextArea/Form';
import { ThemeContext } from '../../../contexts/themeContext';
import React from 'react';
import { useStore } from '../../../app/stores/store';
import { observer } from 'mobx-react-lite';

  const MAX_VERTICAL_WIDTH = '600px';
  const MAX_HORIZONTAL_WIDTH = '400px';

  export const useInputStyles = makeStyles({
    vertical: {
        width: '100%',
        maxWidth: MAX_VERTICAL_WIDTH,
    },
    horizontal:  {
        '@media screen and (min-width: 1565px)': {
            width: MAX_HORIZONTAL_WIDTH,
        },
        '@media screen and (min-width: 1024px)': {
          width: 'calc(100vw - 844px)', 
       
        },
        '@media screen and (max-width: 850px)': {
            width: 'calc(100vw - 172px)',
        },
        maxWidth: MAX_HORIZONTAL_WIDTH,
    },
    manualFormWidth: {
         '@media screen and (max-width: 850px)': {
            maxWidth: 'calc(100vw - 172px)',
        }
    },
    modal: {
        width: MODAL_WIDTH,
    }
  });


const log = Debug('ReackHookForm:Input');
const InputForm = <Type,>(props: IRHFComponentProps<Type>) => {
    const { systemStore, layoutStore } = useStore();
    const [hasFocus, setFocus] = useState(false);


    const handleFocus = () => {
        systemStore.setDisableNavigation(true);
        setFocus(true);
    }

    const name = unionToString<Type>(props.name);
    const { verticalFormAlignment } = React.useContext(ThemeContext);
    const styles = useInputStyles();

    useEffect(() => {
        if (props.isDisabled && hasFocus) {
            setFocus(false);
        }
    }, [props.isDisabled, hasFocus]);

    const handleBlur = (RHFOnBlur: () => void) => {
        systemStore.setDisableNavigation(false);
        setFocus(false);
        RHFOnBlur(); // This is the React Hook Form onBlur event.
        if (props.onBlur) props.onBlur();
    };

    const {
        control,
        formState: { errors }
    } = useFormContext();
    const { isModal } = useGlobalFormContext();

  
    const className = props.formWidth && layoutStore.windowDimensions.width > 1024  ? undefined: assignClassName(isModal, verticalFormAlignment, styles)
    const inlineStyle = props.formWidth ?{ 
        width: layoutStore.windowDimensions.width < 1280 ? '100%' : props.formWidth, 
        maxWidth: props.formWidth ? props.formWidth : undefined
        } 
    : undefined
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
                    if (props.keyboardKey === KeyboardKey.tab) {
                        setFocus(false);
                    }
                }
            },
            [props.keyboardKey ?? KeyboardKey.tab],
             props.keyboardKey && hasFocus
        );
    }

    return (
        <Controller
            control={control}
            name={name}
            render={({ field: { onChange, value, onBlur, ref  }, }) => (
                <Input 
                    ref={ref}
                    id={props.id ?? useId('input')}
                    name={name}
                    data-testid={props.name}
                    onChange={onChange}
                    value={value}
                    size={layoutStore.fontSize}
                    onFocus={() => handleFocus()}
                    onBlur={() => handleBlur(onBlur)}
                    tabIndex={props.tabIndex ?? undefined}
                    style={inlineStyle}
                    className={className}
                   
                />
            )}
        />
    );
};
export default observer(InputForm);
