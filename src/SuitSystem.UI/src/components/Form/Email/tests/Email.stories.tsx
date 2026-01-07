import React from 'react';

import { Meta, StoryObj } from '@storybook/react-vite';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import * as yup from 'yup';
import Form from '../../index';

type Story = StoryObj<typeof Form.Context>;
const meta: Meta<typeof Form.Context> = {
    title: 'Components/Forms/Email',
    component: Form.Context,
    subcomponents: {
        Input: Form.Input
    },
    tags: ['autodocs']
};
export default meta;

export const Context: Story = {
    render: () => {
        /**
         * Use email has a default validation object
         */
        const validation = yup
            .object({
                ...Form.emailValidation
            })
            .required();

        type IFormData = yup.Asserts<typeof validation>;

        const defaultValues: IFormData = {
            Email: ''
        };

        return (
            <>
                <Form.Context<IFormData>
                    defaultValues={defaultValues}
                    validation={validation}
                >
                    <Form.InputContainer>
                        <Form.Email />

                        <div style={{ height: '150px' }} />
                    </Form.InputContainer>
                    <Form.ButtonContainer>
                        <Form.SaveButton
                            onSubmit={(data) => {
                                console.log(data);
                            }}
                        />
                        <Form.ResetButton />
                    </Form.ButtonContainer>
                </Form.Context>
            </>
        );
    }
};
