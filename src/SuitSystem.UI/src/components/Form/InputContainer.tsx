import React from 'react';
import { FormProvider } from 'react-hook-form';
import useGlobalFormContext from '../../hooks/useFormContext';
import { useConfirmNavigation } from '../../hooks/useConfirmNavigation';

export interface IOwnProps {
    children: React.ReactNode;
}

export const InputContainer = (props: IOwnProps) => {
    const { isDisabled, methods } = useGlobalFormContext();

    const isDirty = methods ? methods.formState.isDirty : false;
     const isSubmitting = methods ? methods.formState.isSubmitting : false;
    const isSubmitSuccessful = methods
        ? methods.formState.isSubmitSuccessful
        : false;
    /**
     * Why this useEffect?
     * After the form is submitted, the react page may update form data.
     * This useEffect will reset the form default values to the updated data that was submitted.
     */
    React.useEffect(() => {
        if (isSubmitSuccessful) {
            methods?.reset(methods.getValues());
        }
    }, [isSubmitSuccessful]);
    
   
    if (!methods) throw new Error('Form must be used within a Form Context');
     useConfirmNavigation(isSubmitting ? false : isDirty);
    return (
        <>
            <FormProvider {...methods}>
                <>
                    <form>
                        <fieldset
                            style={{
                                border: 'none',
                                padding: 0,
                                margin: 0,
                                width: '100%'
                            }}
                            disabled={isDisabled}
                        >
                            {props.children}
                        </fieldset>
                    </form>
                </>
            </FormProvider>
        </>
    );
};
