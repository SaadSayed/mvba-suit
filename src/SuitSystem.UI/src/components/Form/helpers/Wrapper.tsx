import React, { ReactNode } from 'react';
import { IRHFBaseProps, IRHFComponentProps } from '../interfaces';
import { Button, Field, InfoLabel, tokens } from '@fluentui/react-components';
import { ErrorMessage } from '@hookform/error-message';
import { makeStyles } from '@fluentui/react-components';
import { ThemeContext } from '../../../contexts/themeContext';
import useFormContext from '../../../hooks/useFormContext';
import { unionToString } from '../../../app/utilities/types/unionToString';

const useStyles = makeStyles({
    root: {
        margin: '3px 0px',
    },
    rootVertical: {
        margin: '9px 0px',
    },
    field: {
     display: 'flex',
       flexDirection: 'row',
       alignItems: 'right',
    },
    label: {
        paddingRight: '6px',
        textAlign: 'right',
         '@media screen and (min-width: 1660px)': {
            width: '250px',
        },
        '@media screen and (min-width: 1565px)': {
            width: '200px',
        },
        '@media screen and (min-width: 1024px)': {
         width: '136px',      
        },
        '@media screen and (max-width: 850px)': {
           width: '136px',
        },
    },
    labelText: {
        fontWeight: tokens.fontWeightSemibold,
    },
    input: {
        flexGrow: 1,
    }
});

export interface IOwnProps<T> extends IRHFComponentProps<T> {
    children?: React.ReactNode;
}

/**
 * Wrapper for form components
 * @param props
 * @returns
 */
const Wrapper = <T,>(props: IOwnProps<T>) => {
    const styles = useStyles();
    const { verticalFormAlignment } = React.useContext(ThemeContext);
    const name = unionToString<T>(props.name);

    const { methods, isModal } = useFormContext();

    const isError =
        typeof methods?.formState?.errors?.[`${props.name}`] !== 'undefined';

    const message = isError ? (
        <ErrorMessage errors={methods.formState.errors} name={name} />
    ) : (
        ''
    );
    const hasLabel = props.label && props.label.length > 0;
    if (!hasLabel) {
        return <>{props.children}</>;
    }

    return (
        <div className={verticalFormAlignment ? styles.rootVertical : styles.root}>
            <Field
                id={props.id ?? name}
                className={(isModal || verticalFormAlignment) ? undefined : styles.field}
                label={
                    <div
                        className={
                            isModal
                                ? ''
                                : verticalFormAlignment
                                  ? ''
                                  : styles.label
                        }
                    >
                        <InfoLabel info={props.info}><span className={styles.labelText}>{props.label}</span></InfoLabel>
                    </div>
                }
                validationMessage={message}
                orientation={
                    isModal
                        ? 'vertical'
                        : props.forceHorizontal ? 
                        'horizontal'
                        : verticalFormAlignment
                          ? 'vertical'
                          : 'horizontal'
                }
            >
                <>
                    <div className={styles.input}>{props.children}</div>
                </>
            </Field>
        </div>
    );
};
export default Wrapper;
