import { ReactNode } from 'react';
import Form from '..';
import { createInput } from './createInput';
import { FormBuilderProps } from './interfacess';
import * as yup from 'yup';

const Builder = (props: FormBuilderProps) => {
    const formArr: ReactNode[] = [];
    let defaultValues = {};
    let validation = {};

    // TODO - Add a component type 
    props.inputs.forEach((ele) => {
        const form = createInput(ele);
        formArr.push(form.component);
        defaultValues =  {...defaultValues, ...form.defaultValue }
        validation = {...validation, ...form.validation}
    });
    const validationSchema = yup.object().shape(validation);
    
    return (
        <Form.Context defaultValues={defaultValues} validation={validationSchema}>
            <Form.InputContainer>
                {formArr}
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton onSubmit={props.onSubmit} />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </Form.Context>
    )
};
export default Builder;