import * as yup from 'yup';
import { IFormConfig } from './PageWithPanelScroll';

export function createFormConfig<T extends {}>({
    defaultValues,
    onSubmit,
    validation
}: {
    defaultValues: T;
    onSubmit: (data: T) => void;
    validation: yup.ObjectSchema<T>;
}): IFormConfig<T> {
    return {
        defaultValues,
        onSubmit,
        validation
    };
}
