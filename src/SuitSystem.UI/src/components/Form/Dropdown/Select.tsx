import Debug from 'debug';
import { useEffect, useState } from 'react';
import { Controller, useFormContext } from 'react-hook-form';
import {
    Dropdown as FluentDropdown,
    Option,
    Text
} from '@fluentui/react-components';
import { IListOption } from '../../../app/interfaces/IListOption';
import { KeyboardKey } from '../../../app/utilities/keyPress/keyboardKey';
import { useKeyPress } from '../../../app/utilities/keyPress/useKeyDown';
import useGobalFormContext from '../../../hooks/useFormContext';
import { FormWidth, IRHFComponentProps } from '../interfaces';
import { unionToString } from '../../../app/utilities/types/unionToString';
import { useStore } from '../../../app/stores/store';
import {
    createStringLabelistFromValueList,
    findLabelListGivenValueList,
    findListOptions
} from '../../../app/utilities/listOption/findListOption';
import { set } from 'date-fns';
import { printListOptions } from '../../../app/utilities/listOption/printListOptions';
import { useSpanStyles } from '../Span';

const log = Debug('components:ReactHookForm:DropDown');
export interface IOwnProps<T> extends IRHFComponentProps<T> {
    list: IListOption[];
}

function getSelectWidth(
    size: 'small' | 'medium' | 'large'
): string | undefined {
    switch (size) {
        case 'small':
            return FormWidth.Small;
        case 'large':
            return undefined;
        default:
            return FormWidth.Medium;
    }
}

export const Select = <T,>(props: IOwnProps<T>) => {
    const { layoutStore } = useStore();
    const name = unionToString<T>(props.name);
    const styles = useSpanStyles();
    const [hasFocus, setFocus] = useState(false);
    const { isDisabled, defaultValues, currentValues, isView } =
        useGobalFormContext();
    const defaultLabels = createStringLabelistFromValueList(
        currentValues[name],
        props.list
    );
    const handleFocus = () => setFocus(true);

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

    const width = props.formWidth
        ? props.formWidth
        : getSelectWidth(layoutStore.fontSize);
    const inlineStyle = props.formWidth
        ? {
              width: layoutStore.windowDimensions.width < 1280 ? '100%' : width,
              maxWidth: width
          }
        : undefined;
    return (
        <Controller
            control={control}
            name={name}
            render={({ field }) => {
                if (isView) {
                    const selectedOptions = findListOptions(
                        field.value,
                        props.list
                    );

                    return (
                        <div
                            style={{
                                paddingTop: '6px'
                            }}
                        >
                            <Text className={styles.span}>
                                {printListOptions(selectedOptions)}
                            </Text>
                        </div>
                    );
                }

                return (
                    <>
                        <FluentDropdown
                            value={createStringLabelistFromValueList(
                                field.value,
                                props.list
                            )}
                            selectedOptions={field.value}
                            onOptionSelect={(_, data) => {
                                field.onChange(data.selectedOptions);
                                createStringLabelistFromValueList(
                                    data.selectedOptions,
                                    props.list
                                );
                            }}
                            onFocus={() => handleFocus()}
                            tabIndex={props.tabIndex ?? undefined}
                            disabled={isDisabled || props.isDisabled}
                            size={layoutStore.fontSize}
                            data-testid={id}
                            onBlur={() => handleBlur(field.onBlur)}
                            multiselect
                            
                            style={inlineStyle}
                        >
                            <>
                                {props.list && props.list.length > 0 ? (
                                    props.list.map((option, index) => (
                                        <Option
                                            key={option.value}
                                            value={option.value}
                                        >
                                            {option.label}
                                        </Option>
                                    ))
                                ) : (
                                    <></>
                                )}
                            </>
                        </FluentDropdown>
                    </>
                );
            }}
        />
    );
};
