import React from 'react';
import { Meta, StoryObj } from '@storybook/react-vite';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import * as yup from 'yup';
import Form from '../../index';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import { sleep } from '../../../../app/utilities/test_utilities/sleep';

const Template = () => {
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
};

type Story = StoryObj<typeof Template>;

const meta: Meta<typeof Template> = {
    title: 'Components/Forms/Email',
    component: Template,
    tags: ['autodocs']
};
export default meta;

export const TestEmailValidation: Story = {
    args: {},
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Fill in an email.', async () => {
            const email = canvas.getByLabelText('Email');
            await userEvent.type(email, 'my email');
        });

        await step('Submit the form.', async () => {
            const submit = canvas.getByText('Save');
            await userEvent.click(submit);
        });

        await step('Expect an error message.', async () => {
            const validationError =
                canvas.getAllByText(/Enter a valid email./i);
            expect(validationError).toBeTruthy();
        });
    }
};
// NOTE: Email without a dot is valid. https://developer.mozilla.org/en-US/docs/Web/HTML/Element/input/email#validation
export const TestEmailCharAtalidation: Story = {
    args: {},
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Fill in an email.', async () => {
            const email = canvas.getByLabelText('Email');
            await userEvent.type(email, 'myemail.com');
        });

        await step('Submit the form.', async () => {
            const submit = canvas.getByText('Save');
            await userEvent.click(submit);
        });

        await step('Expect an error message.', async () => {
            const validationError =
                canvas.getAllByText(/Enter a valid email./i);
            expect(validationError).toBeTruthy();
        });
    }
};

export const TestEmailSuccessValidation: Story = {
    args: {},
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Fill in an email.', async () => {
            const email = canvas.getByLabelText('Email');
            await userEvent.type(email, 'myemail@domain.com');
        });

        await step('Submit the form.', async () => {
            const submit = canvas.getByText('Save');
            await userEvent.click(submit);
        });
    }
};
