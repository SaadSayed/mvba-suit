import { expect } from 'storybook/test';
import type { Meta, StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import * as yup from 'yup';
import React from 'react';
import Form from '../../../../../../../../components/Form';
import { specificYearValidation } from '../validation';
import SpecificYear from '../SpecificYear';
import { TAX_YEAR_DEFAULTS } from '../defaults';

const validation = yup
    .object({
        ...specificYearValidation
    })
    .required();
interface FormData extends yup.Asserts<typeof validation> {}

const Template = (args: any) => {
    return (
        <>
            <Form.Context<FormData>
                defaultValues={args.defaults}
                validation={validation}
            >
                <Form.InputContainer>
                    <SpecificYear />
                </Form.InputContainer>
                <Form.ButtonContainer>
                    <Form.SaveButton onSubmit={() => {}} />
                    <Form.ResetButton />
                </Form.ButtonContainer>
            </Form.Context>
        </>
    );
};

const meta: Meta<typeof Template> = {
    title: 'Pages/Mailouts/LetterTemplates/TaxYears/SpecificYear',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Primary: Story = {
    args: {
        defaults: TAX_YEAR_DEFAULTS
    }
};

export const SpecificYearTrue: Story = {
    args: {
        defaults: {
            CurrentYearRequirement: 'may',
            PriorYearRequirement: 'must',
            SpecificYearSelection: true
        }
    }
};

export const TestSpecificYear: Story = {
    args: {
        defaults: TAX_YEAR_DEFAULTS
    },
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Set specific year to true', async () => {
            const specificYear: HTMLButtonElement = canvas.getByRole(
                'checkbox',
                { name: 'Specific Year Selection' }
            );
            await userEvent.click(specificYear);
        });

        await step('Set owe year to must ', async () => {
            const oweYear = canvas.getByTestId('currentYearRequirement');
            await userEvent.selectOptions(oweYear, 'must');
            expect(oweYear).toHaveValue('must');
        });

        await step('Set owe year to must ', async () => {
            const oweYear = canvas.getByTestId('priorYearRequirement');
            await userEvent.selectOptions(oweYear, 'may');
            expect(oweYear).toHaveValue('may');
        });
    }
};
