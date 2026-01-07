import Wrapper from '../helpers/Wrapper';

import { makeStyles, ToggleButton, useId } from '@fluentui/react-components';
import { Controller, useFormContext } from 'react-hook-form';
import { CheckmarkIcon } from '../../icons/CheckmarkIcon';
import useGlobalFormContext from '../../../hooks/useFormContext';
import { unionToString } from '../../../app/utilities/types/unionToString';
import { assignClassName, useTextAreaStyles } from '../TextArea/Form';
import React from 'react';
import { ThemeContext } from '../../../contexts/themeContext';

export interface IOwnProps<T> {
    id?: string;
    label: string;
    name: T;
}
const useStyles = makeStyles({
    text: {
        paddingTop: '3px',

        alignItems: 'left',
        textAlign: 'left'
    },
    wrapper: {
        columnGap: '15px',
        display: 'flex',
        float: 'left',
        width: '50vw'
    }
});

export const ToggleSelection = <T,>(props: IOwnProps<T>) => {
    const { control } = useFormContext();
    const name = unionToString<T>(props.name);
    const id = useId(props.id ?? name);
    const styles = useStyles();
    const widthStyles = useTextAreaStyles();
    const { methods, isModal, defaultValues } = useGlobalFormContext();
    const { verticalFormAlignment } = React.useContext(ThemeContext);

    const className = assignClassName(
        isModal,
        verticalFormAlignment,
        widthStyles
    );

    const handleToggle = () => {
        const v = methods.getValues(`Selected${name}`);
        const d = defaultValues[`Selected${name}`];
        if (!v === d) {
            methods.resetField(`Selected${name}`);
        } else {
            methods.setValue(`Selected${name}`, !v, {
                shouldDirty: true
            });
        }
    };

    return (
        <>
            <Wrapper label={props.label} name={name} id={id}>
                <Controller
                    control={control}
                    name={name}
                    render={({ field: { onChange, value, onBlur, ref } }) => (
                        <>
                            {value ? (
                                <div className={className}>
                                    <ToggleButton
                                        icon={<CheckmarkIcon />}
                                        appearance="outline"
                                        className={styles.text}
                                        checked={methods.getValues(
                                            `Selected${name}`
                                        )}
                                        onClick={handleToggle}
                                    >
                                        {value}
                                    </ToggleButton>
                                </div>
                            ) : (
                                <></>
                            )}
                        </>
                    )}
                />
            </Wrapper>
            <Controller
                control={control}
                name={`Selected${name}`}
                render={() => <></>}
            />
        </>
    );
};
