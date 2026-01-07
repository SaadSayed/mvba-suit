import Form from '..';
import { FormInputDefinition, FormInputReturn } from './interfacess';
import * as yup from 'yup';

export const createInput = (
    props: FormInputDefinition
): FormInputReturn<any> => {
    return {
        component: <Form.Input label={props.label} name={props.name} />,
        defaultValue: {[props.name]:  props.defaultValue ?? ''},
        validation:
            props.validation === 'required'
                ? {
                      [props.name]: yup
                          .string()
                          .required(`${props.label} is required`)
                  }
                : { [props.name]: yup.string() }
    };
};
