import useFormContext from '../../../hooks/useFormContext';
import Debug from 'debug';
import { Button, DialogTrigger, Spinner } from '@fluentui/react-components';

import { SaveIcon } from '../../icons';
import { ReactNode } from 'react';
import { KeyboardKey } from '../../../app/utilities/keyPress/keyboardKey';
import { useKeyPress } from '../../../app/utilities/keyPress/useKeyDown';

const log = Debug('components:Form:buttons:SaveButton');

export interface IFormSaveButton  {
    // eslint-disable-next-line
    onSubmit: (data: any) => void; // TODO: fix this any type
    isLoading?: boolean;
    allowSubmit?: boolean;
    text?: string;
    icon?: ReactNode;
    appearance?: 'primary' | 'outline' | 'subtle' | 'transparent';
    keyboardShortcut?: KeyboardKey;
}

/**
 * Form Save Button. To be used within a HookForm Context
 * @param props text
 */
export const SaveButton = (props: IFormSaveButton) => {
    const { isModal, methods } = useFormContext();
  
    if (methods === undefined) {
        throw new Error('Form Save Button must be used within a Form Context');
    }
    const icon = props.icon ? props.icon : <SaveIcon />;
    const isSubmitting = methods ? methods.formState.isSubmitting : false;
    const disabled = props.isLoading || isSubmitting;

    if (props.keyboardShortcut) {
        useKeyPress(() => {
            if (!disabled) {
                methods.handleSubmit(props.onSubmit)();
            }
        }, [props.keyboardShortcut], true);
    }

    const SButton = () => (
        <Button
            {...props}
            disabled={disabled}
            appearance={props.appearance ? props.appearance : 'primary'}
            icon={(props.isLoading || isSubmitting) ? <Spinner size="extra-tiny" /> : <>{icon}</>}
            onClick={methods.handleSubmit(props.onSubmit)}
        >
            {props.text ? props.text : 'Save'}
        </Button>
    );
    if (isModal) {
        log('Rendering SaveButton as DialogTrigger');
        return (<>
        <DialogTrigger disableButtonEnhancement>
            <SButton />
        </DialogTrigger>
        </>)
    }
    return <SButton />;
};
