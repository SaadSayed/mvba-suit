import { ReactNode, SetStateAction, useEffect, useState } from 'react';
import { useForm, useWatch } from 'react-hook-form';
import * as yup from 'yup';
import FormContext from '../../contexts/formContext';
import { FormTimeOutMessage } from './FormTimeoutMessage';
import { yupResolver } from '@hookform/resolvers/yup';
import { useLocation, useNavigate, useParams } from "react-router-dom";
import Debug from 'debug';
import { IFormComment } from '../../app/interfaces/IFormComment';

const log = Debug('components:form:context');
const mode = import.meta.env.MODE;

export interface IFormContext<T> {
    isModal?: boolean;
    defaultValues: T | undefined;
    validation: yup.ObjectSchema<T | any>;
    children: ReactNode;
    isLoading?: boolean;
    isView?: boolean; // Non-editable view
    isDisabled?: boolean;
    comments?: IFormComment[];
    updateComment?: (comment: string, id: string) => void;
    broadcastChannel?: BroadcastChannel;
}

/**
 * Form Context should wrap ALL form components to allow global access to form state.
 *
 * Form state is managed by React-Hook-Form https://react-hook-form.com
 *
 * Validation schema uses Yup https://github.com/jquense/yup
 * @param props
 * @returns A Hook-Form Wrapper Component
 */
const RenderForm = <T extends {}>({
    isModal = false,
    isDisabled = false,
    defaultValues,
    validation,
    comments = [],
    updateComment,
    children,
    isLoading = false,
    isView = false,
    broadcastChannel
}: IFormContext<T>) => {
    const location = useLocation();
    const navigate = useNavigate();
    const [currentValues, setCurrentValues] = useState<T | undefined>(
        defaultValues
    );

    const { id, id2, id3 } = useParams<{
        id: string;
        id2: string | undefined;
        id3: string | undefined;
    }>();
    const methods = useForm({
        defaultValues: defaultValues || {},
        resolver: yupResolver(validation, {
            stripUnknown: true,
            abortEarly: false
        }),
        resetOptions: {
            keepDirtyValues: false,
            keepErrors: false
        }
    });

    if (broadcastChannel && id) {
        broadcastChannel.onmessage = (e) => {
            log('Received update message', e.data.data);
            if (
                e.data.message === 'update' &&
                (e.data.id === id || e.data.id === id2 || e.data.id === id3)
            ) {
                log('Resetting form wih Page Id: ', id);
                methods.reset(e.data.data);
            } else if (
                e.data.message === 'delete' &&
                (e.data.id === id || e.data.id === id2 || e.data.id === id3)
            ) {
                log('Deleting form wih Page Id: ', id);
                if (e?.data?.routeOnDelete) {
                    navigate(e.data.routeOnDelete);
                } else {
                    log('Unknown message received, ignoring:', e.data.message);
                    window.location.reload();
                }
            } else if (
                e.data.message === 'reload' &&
                (e.data.id === id || e.data.id === id2 || e.data.id === id3)
            ) {
                log('Reloading form wih Page Id: ', id);
                window.location.reload();
            } else {
                window.location.reload();
            }
        };
    }
    const isModalForm = isModal ? true : false;

    const formData = useWatch({
        control: methods.control
    });

    useEffect(() => {
        if (Object.keys(formData).length > 0) {
            setCurrentValues(formData as SetStateAction<T>);
        }
    }, [formData]);

    useEffect(() => {
        log('path name change: ', location.pathname);
        methods.reset(undefined);
        setCurrentValues(defaultValues);
    }, [location.pathname]);

    // DO NOT useMemo here!!!
    const contextValues = {
        isDisabled,
        isView,
        isModal: isModalForm,
        defaultValues: defaultValues,
        currentValues,
        methods,
        comments,
        updateComment
    };
    const errors = contextValues?.methods?.formState?.errors;

    if (errors && Object.keys(errors).length > 0) {
        console.warn(
            'Form Context Errors',
            contextValues.methods.formState.errors
        );
    }

    return (
        <>
            <FormContext.Provider value={contextValues}>
                {children}
            </FormContext.Provider>
        </>
    );
};

export const Context = <T extends {}>({
    isModal = false,
    isDisabled = false,
    defaultValues,
    validation,
    comments = [],
    updateComment,
    children,
    isLoading = false,
    isView = false,
    broadcastChannel
}: IFormContext<T>) => {
    if (!defaultValues || isLoading) {
        log('Form Context Error: defaultValues is required');
        return <FormTimeOutMessage />;
    }

    return (
        <RenderForm
            isModal={isModal}
            isDisabled={isDisabled}
            defaultValues={defaultValues}
            validation={validation}
            comments={comments}
            updateComment={updateComment}
            isLoading={isLoading}
            isView={isView}
            broadcastChannel={broadcastChannel}
        >
            {children}
        </RenderForm>
    );
};
