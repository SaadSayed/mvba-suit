import useFormContext from '../../../hooks/useFormContext';
import { Button } from '@fluentui/react-components';
import { ResetIcon } from '../../icons';

/**
 * Form Reset Button. To be used within a HookForm Context
 * @param props text
 */
export interface IResetButtonProps {
    defaults?: any;
    text?: string;
}

export const ResetButton = (props: IResetButtonProps) => {
    const { isDisabled, methods } = useFormContext();
    if (isDisabled) return <></>;
    if (!methods)
        throw new Error('Form Reset Button must be used within a Form Context');

    // If new defaults are given do not disable the button
    const isDiry = props.defaults ? true : methods?.formState.isDirty;

    const handleReset = () => {
        if (props.defaults) {
            methods?.reset(props.defaults, { keepDirty: true });
        } else {
            methods?.reset();
        }
    };

    return (
        <Button icon={<ResetIcon />} onClick={handleReset} disabled={!isDiry}>
            {props.text ? props.text : 'Reset'}
        </Button>
    );
};
