import { ErrorMessage } from '@hookform/error-message';
import { useFormContext } from 'react-hook-form';

export interface IOwnProps {
    name: string; // This is the form property name
    error?: string; // Custom Error
    className?: string;
}

export const DisplayError = (props: IOwnProps) => {
    const methods = useFormContext();

    // We don't have an error don't print the span to the DOM
    if (!methods?.formState?.errors[props.name] && !props.error) return <></>;

    const displayError = props.error ?? '';
    const className = props.className ? props.className : '';

    return (
        <>
            <span
                className={`error-label ${className}`}
                id={`${props.name}-error`}
                data-testid={`${props.name}-error`}
            >
                <ErrorMessage
                    errors={methods.formState.errors}
                    name={props.name}
                />
                {displayError}
            </span>
        </>
    );
};
