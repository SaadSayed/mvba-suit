import { expect } from 'storybook/test';
import type { Meta, StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import * as yup from 'yup';
import React from 'react';
import Form from '../../../../../../components/Form';
import { letterValidation } from '../LetterDetails/letterValidation';
import { LETTER_DEFAULTS } from '../LetterDetails/LETTER_DEFAULTS';
import { Letter } from '../LetterDetails/Letter';

const validation = yup
    .object()
    .shape({
        ...letterValidation
    })
    .required();
interface FormData extends yup.Asserts<typeof validation> {}

const LetterTemplatePage = () => {
    return (
        <>
            <Form.Context<FormData>
                defaultValues={LETTER_DEFAULTS}
                validation={validation}
            >
                <Form.InputContainer>
                    <Letter />
                </Form.InputContainer>
                <Form.ButtonContainer>
                    <Form.SaveButton onSubmit={() => {}} />
                    <Form.ResetButton />
                </Form.ButtonContainer>
            </Form.Context>
        </>
    );
};

const meta: Meta<typeof LetterTemplatePage> = {
    title: 'Pages/Mailouts/LetterTemplates/LetterPanel',
    component: LetterTemplatePage
};
export default meta;
type Story = StoryObj<typeof LetterTemplatePage>;

export const Primary: Story = {
    args: {}
};
export const NameValidation: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step('Fill in a description.', async () => {
            const description: HTMLInputElement = canvas.getByRole('textbox', {
                name: /description/i
            });
            await userEvent.type(description, 'letter description');
            expect(description).toHaveValue('letter description');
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
export const AccountValidation: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step('Fill in a max number of accounts.', async () => {
            const description: HTMLInputElement = canvas.getByRole('textbox', {
                name: /Max number of acounts per letter/i
            });
            await userEvent.type(description, 'two');
            await expect(description).toHaveValue('two');
        });

        await step('Click Save', async () => {
            const saveButton = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(saveButton);
        });

        await step('Expect validation error message', async () => {
            const validationError = canvas.getAllByText(
                /this field may only contain numeric digits./i
            );
            expect(validationError.length).toBeGreaterThan(0);
        });
    }
};
