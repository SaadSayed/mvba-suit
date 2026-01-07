import * as yup from 'yup';
import 'yup-phone-lite';
import Form from '../..';
import { phoneValidation } from '../validation';
import { IPhoneWithExtensionFormNames } from '../interfaces';
import Debug from 'debug';
import { StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import { sleep } from '../../../../app/utilities/test_utilities/sleep';

const log = Debug('stories:PhoneWithExtension');

const Template = () => {
    const validationSchema = yup
        .object()
        .shape({
            ...phoneValidation
        })
        .required();

    const defaultValues: IPhoneWithExtensionFormNames = {
        PhoneNumber: '',
        PhoneExtension: ''
    };
    const onSubmit = (data: any) => {
        log('submit: ', data);
    };

    return (
        <Form.Context
            defaultValues={defaultValues}
            validation={validationSchema}
        >
            <Form.InputContainer>
                <Form.PhoneWithExtension />
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton onSubmit={onSubmit} />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </Form.Context>
    );
};

const meta = {
    title: 'Components/Forms/PhoneWithExtension',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Primary: Story = {
    args: {}
};
export const TestPhoneValidation: Story = {
    args: {},
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Fill in a phone number.', async () => {
            await sleep(1000); // Form needs time to setup.
            const phoneNumber: HTMLInputElement =
                canvas.getByTestId('PhoneNumber');
            await userEvent.type(phoneNumber, '5555555555');
            expect(phoneNumber).toHaveValue('(555) 555-5555');
        });

        await step('Click Save', async () => {
            const saveButton = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(saveButton);
        });

        await step('Expect validation error message', async () => {
            const validationError = canvas.getAllByText(
                /Enter a valid US or Canadian phone number./i
            );
            expect(validationError).toBeTruthy();
        });
    }
};
export const TestExtensionValidation: Story = {
    args: {},
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Fill in a phone number.', async () => {
            await sleep(1000); // Form needs time to setup.
            const phoneNumber: HTMLInputElement =
                canvas.getByTestId('PhoneNumber');
            await userEvent.type(phoneNumber, '5123233200');
            expect(phoneNumber).toHaveValue('(512) 323-3200');
        });

        await step('Fill in an extension.', async () => {
            const phoneExtension: HTMLInputElement =
                canvas.getByTestId('PhoneExtension');
            await userEvent.type(phoneExtension, 'Two');
            expect(phoneExtension).toHaveValue('Two');
        });

        await step('Click Save', async () => {
            const saveButton = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(saveButton);
        });

        await step('Expect validation error message', async () => {
            const validationError = canvas.getAllByText(
                /Extension must be a number/i
            );
            expect(validationError).toBeTruthy();
        });
    }
};
