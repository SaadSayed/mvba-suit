import type { StoryObj } from '@storybook/react-vite';
import Form from '../../../../../../../components/Form';
import { processingValidation } from '../validation';
import * as yup from 'yup';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import Processing from '../index';

const validation = yup
    .object({
        ...processingValidation
    })
    .required();
type FormData = yup.Asserts<typeof validation>

const Template = (args: { defaultValues: FormData }) => {
    return (
        <>
            <Form.Context<FormData>
                defaultValues={args.defaultValues}
                validation={validation}
            >
                <Form.InputContainer>
                    <Processing />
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
    title: 'Pages/Mailouts/JurisdictionDefaults/LetterDefaults/Form/Processing',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Primary: Story = {
    args: {
        defaultValues: {
            NumberOfMonths: '',
            MinimumAmount: '5'
        }
    }
};
export const TestMonthValidation: Story = {
    args: {
        defaultValues: {
            NumberOfMonths: '',
            MinimumAmount: '5'
        }
    },
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Select Minimum Amount', async () => {
            const amount = canvas.getByRole('textbox', {
                name: /minimum amount/i
            });
            await userEvent.type(amount, '.00');
        });
        await step('Click Save', async () => {
            const saveButton = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(saveButton);
        });
        await step('Expect validation error message', async () => {
            const validationError = canvas.getAllByText(
                /Number of Months is required/i
            );
            expect(validationError.length).toBeGreaterThan(0);
        });
    }
};

export const TestCurrencyValidation: Story = {
    args: {
        defaultValues: {
            NumberOfMonths: '',
            MinimumAmount: '5'
        }
    },
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Select Minimum Amount', async () => {
            const amount = canvas.getByRole('textbox', {
                name: /minimum amount/i
            });
            await userEvent.type(amount, '.tt');
        });
        await step('Click Save', async () => {
            const saveButton = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(saveButton);
        });
        await step('Expect validation error message', async () => {
            const validationError = canvas.getAllByText(
                /Currency must be a valid number/i
            );
            expect(validationError.length).toBeGreaterThan(0);
        });
    }
};
