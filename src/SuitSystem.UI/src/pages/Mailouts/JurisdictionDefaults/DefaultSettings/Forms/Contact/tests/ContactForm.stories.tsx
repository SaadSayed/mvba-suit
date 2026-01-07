import type { StoryObj } from '@storybook/react-vite';
import React from 'react';
import * as yup from 'yup';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import Form from '../../../../../../../components/Form';
import { contactValidation } from '../validation';
import Contact from '..';

const ContactForm = () => {
    const validation = yup
        .object()
        .shape({
            ...contactValidation
        })
        .required();

    return (
        <>
            <Form.Context
                validation={validation}
                defaultValues={{
                    ContactName: '',
                    ContactType: '',
                    ContactPhone: '',
                    ContactFax: '',
                    Email: ''
                }}
            >
                <Form.InputContainer>
                    <Contact />
                </Form.InputContainer>
                <Form.ButtonContainer>
                    <Form.SaveButton onSubmit={() => {}} />
                    <Form.ResetButton />
                </Form.ButtonContainer>
            </Form.Context>
        </>
    );
};
const meta = {
    title: 'Pages/Mailouts/JurisdictionDefaults/DefaultSettings/ContactForm',
    component: ContactForm
};
export default meta;
type Story = StoryObj<typeof ContactForm>;

export const Primary: Story = {
    args: {}
};
export const TestNameValidation: Story = {
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Enter a contact type to dirty the form', async () => {
            const nameInput = canvas.getByRole('textbox', {
                name: /contact type/i
            });
            await userEvent.type(nameInput, 'Legal Assistant');
        });

        await step('Click Save', async () => {
            const saveButton = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(saveButton);
        });

        await step('Expect validation error message', async () => {
            const validationError = canvas.getAllByText(/Name is required/i);
            expect(validationError.length).toBeGreaterThan(0);
        });
    }
};
