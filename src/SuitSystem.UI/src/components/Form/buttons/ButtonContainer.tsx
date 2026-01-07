import {
    makeStyles,
    tokens,
    shorthands,
    DialogTrigger,
    Button,
} from '@fluentui/react-components';
import useGlobalFormContext from '../../../hooks/useFormContext';

import { useConfirmNavigation } from '../../../hooks/useConfirmNavigation';
import { useEffect } from 'react';

export interface IOwnProps {
    children: React.ReactNode;
    isReady?: boolean;
}

const isDev = import.meta.env.DEV;
const mode = import.meta.env.MODE;

export const buttonContainerStyles = makeStyles({
    wrapper: {
        columnGap: '15px',
        display: 'flex',
        justifyContent: 'center',
        ...shorthands.padding('10px'),
        width: '100%'
    },
    modalWrapper: {
        display: 'flex',
        justifyContent: 'center',
        width: '100%',
        paddingTop: '10px',
        paddingBottom: '10px',
        columnGap: '15px'
    },
    fixedBottom: {
        position: 'fixed',
        bottom: 0,
        left: 0,
        zIndex: 105
    },
    modalBottom: {
        marginTop: '100px',
        zIndex: 0
    },
    unsavedChanges: {
        backgroundColor: tokens.colorPaletteYellowBackground2
    },
    savedChanges: {
        backgroundColor: tokens.colorNeutralBackground3
    }
});

function FormDebugInfo({
    dirtyFieldNames,
    currentValues
}: {
    dirtyFieldNames: string[];
    currentValues: Record<string, any>;
}) {
    if (isDev || mode === 'development') {
        return (
            <div
                style={{
                    position: 'fixed',
                    bottom: 0,
                    right: 0,
                    backgroundColor: 'rgba(0,0,0,0.7)',
                    color: 'white',
                    padding: '10px',
                    zIndex: 1000,
                    maxHeight: '40vh',
                    overflowY: 'auto',
                    fontSize: '10px',
                    font: 'times',
                    lineHeight: '12px',
                    maxWidth: '300px',
                    wordWrap: 'break-word'
                }}
            >
                <div>Form Debug Info:</div>
                <div>Dirty Fields:</div>

                {dirtyFieldNames.map((fieldName) => {
                    const value = (fieldName || '')
                        .split('.')
                        .reduce(
                            (obj: any, key: string) =>
                                obj && key in obj ? obj[key] : undefined,
                            currentValues
                        );
                    const display =
                        value === undefined
                            ? 'undefined'
                            : value === null
                              ? 'null'
                              : typeof value === 'object'
                                ? JSON.stringify(value)
                                : String(value);
                    return (
                        <div key={fieldName}>
                            {fieldName}: {display}
                        </div>
                    );
                })}
            </div>
        );
    }
    return null;
}

export const ButtonContainer = (props: IOwnProps) => {
    const styles = buttonContainerStyles();
    const { methods, isModal, isView, currentValues } = useGlobalFormContext();
    if (isView) {
        return <></>;
    }
    // Extract dirtyFields from formState
    const { dirtyFields } = methods.formState;

    // Get the names of dirty fields
    const dirtyFieldNames = Object.keys(dirtyFields);

    const isDirty = methods
        ? methods.formState.isDirty && dirtyFieldNames.length > 0
        : props.isReady
          ? props.isReady
          : false; // Has the form data changed without a save?
  
    if (!isModal) {
        return (
            <>
                <div
                    id="buttons"
                    className={`${styles.wrapper} ${styles.fixedBottom} ${
                        isDirty ? styles.unsavedChanges : styles.savedChanges
                    }`}
                >
                    {props.children}
                </div>
                <FormDebugInfo
                    dirtyFieldNames={dirtyFieldNames}
                    currentValues={currentValues}
                />
            </>
        );
    }
    return (
        <>
            <div style={{ height: '50px' }} />
            <div
                className={`${styles.modalWrapper} ${styles.fixedBottom} ${
                    isDirty ? styles.unsavedChanges : styles.savedChanges
                }`}
            >
                <DialogTrigger disableButtonEnhancement>
                    <Button appearance="secondary">Close</Button>
                </DialogTrigger>
                {props.children}
            </div>
            <FormDebugInfo
                dirtyFieldNames={dirtyFieldNames}
                currentValues={currentValues}
            />
        </>
    );
};
