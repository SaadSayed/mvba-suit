import Wrapper from '../helpers/Wrapper';
import { makeStyles, useId } from '@fluentui/react-components';
import { Controller, useFormContext } from 'react-hook-form';
import useGlobalFormContext from '../../../hooks/useFormContext';
import ToggleButton from '../../buttons/ToggleButton';
import React from 'react';

export interface IOwnProps {
    id?: string;
    label: string;
    name: string;
    type?: 'check' | 'toggle';
    info?: React.ReactElement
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

export const Toggle = (props: IOwnProps) => {
    const { control } = useFormContext();

    const id = useId(props.id ?? props.name);
    const styles = useStyles();
    const { methods, defaultValues } = useGlobalFormContext();

    const handleToggle = () => {
        const v = methods.getValues(`${props.name}`);
        const d = defaultValues[`${props.name}`];
        if (!v === d) {
            methods.reset({[props.name]: d})
        } else {
            methods.setValue(`${props.name}`, !v, {
                shouldDirty: true
            });
        }
    };

    const type = props.type ? props.type : 'check';

    return (
        <>
            <Wrapper label={props.label} name={props.name} id={id} info={props.info}>
                <Controller
                    control={control}
                    name={props.name}
                    render={({ field: { onChange, value, onBlur, ref } }) => (
                        <>
                            <div className={styles.wrapper}>
                                <ToggleButton
                                    type={type}
                                    checked={methods.getValues(`${props.name}`)}
                                    onClick={handleToggle}
                                ></ToggleButton>
                            </div>
                        </>
                    )}
                />
            </Wrapper>
            <Controller
                control={control}
                name={`Selected${props.name}`}
                render={() => <></>}
            />
        </>
    );
};
