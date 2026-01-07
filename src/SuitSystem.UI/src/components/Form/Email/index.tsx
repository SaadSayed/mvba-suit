import { unionToString } from '../../../app/utilities/types/unionToString';
import { TextBox } from '../TextBox';
import { IRHFComponentProps, IRHFConfigProps } from '../interfaces';
import { EMAIL_FORM_NAMES } from './constants';
import useGlobalFormContext from '../../../hooks/useFormContext';
import { Span } from '../Span';

export interface IEmailFormProps<T> extends IRHFConfigProps {
    name?: T;
    label?: string;
}

export const Email = <Type,>(props: IEmailFormProps<Type>) => {
    const name = props.name ? unionToString(props.name) : EMAIL_FORM_NAMES.Email;
    const { isView } = useGlobalFormContext();
    if (isView) {
        return <Span name={name} label={'Email'} {...props} isEmail/>;
    }
    return <TextBox label={props.label ?? 'Email'} name={name} {...props} />;
};
