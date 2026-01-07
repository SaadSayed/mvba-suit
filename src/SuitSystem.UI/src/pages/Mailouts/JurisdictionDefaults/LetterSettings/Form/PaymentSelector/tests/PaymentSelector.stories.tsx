import type { StoryObj } from '@storybook/react-vite';
import PaymentSelector from '../index';
import Form from '../../../../../../../components/Form';
import { paymentSelectorValidation } from '../validation';
import * as yup from 'yup';
import { userEvent, within } from 'storybook/test';

const validation = yup
    .object({
        ...paymentSelectorValidation
    })
    .required();
type FormData = yup.Asserts<typeof validation>;

const Template = (args: { defaultValues: FormData }) => {
    return (
        <>
            <Form.Context<FormData>
                defaultValues={args.defaultValues}
                validation={validation}
            >
                <Form.InputContainer>
                    <PaymentSelector />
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
    title: 'Pages/Mailouts/JurisdictionDefaults/LetterDefaults/Form/PaymentSelector',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

const information = {
    PaymentInformation:
        'Additional fees may apply if you pay by credit card. Please contact the office for more information.',
    ElectronicPayment:
        'If you would like to pay by credit card, please visit www.certifiedpayments.net or call (866) 549-1010 (Bureau Code 9106177). There will be a nominal fee charged for this service.',
    PayInPerson:
        'If you would like to pay in person you may do so at the office located at 703 N. Mallard, Suite',
    SpecialParagraph1:
        '**** ASSISTANCE FOR PAYMENT OF DELINQUENT PROPERTY TAXES MAY BE AVAILABLE FOR HOMEOWNERS THROUGH THE TEXAS DEPARTMENT OF HOUSING AND COMMUNITY AFFAIRS. FOR INFORMATION GO TO WWW.TEXASHOMEOWNERSASSISTANCE.COM OR CALL (833) 651-3874*****',
    SpecialParagraph2:
        '***IF THIS PROPERTY IS LOCATED IN FRANKSTON ISD, CAYUGA ISD, SLOCUM ISD OR ELKHART ISD, THE AMOUNTS SHOWN DO NOT INCLUDE THOSE TAXES.***'
};

export const Primary: Story = {
    args: {
        defaultValues: {
            SelectedPaymentInformation: false,
            SelectedElectronicPayment: false,
            SelectedPayInPerson: false,
            SelectedSpecialParagraph1: false,
            SelectedSpecialParagraph2: false,
            ...information
        }
    }
};
export const Selected: Story = {
    args: {
        defaultValues: {
            SelectedPaymentInformation: true,
            SelectedElectronicPayment: true,
            SelectedPayInPerson: true,
            SelectedSpecialParagraph1: true,
            SelectedSpecialParagraph2: true,

            ...information
        }
    }
};
export const TestSelector: Story = {
    args: {
        defaultValues: {
            SelectedPaymentInformation: false,
            SelectedElectronicPayment: false,
            SelectedPayInPerson: false,
            SelectedSpecialParagraph1: false,
            SelectedSpecialParagraph2: false,

            ...information
        }
    },
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Select Electronic Payment', async () => {
            const electronicPayment = canvas.getByRole('button', {
                name: information.ElectronicPayment
            });
            await userEvent.click(electronicPayment);
        });
    }
};

export const TestSave: Story = {
    args: {
        defaultValues: {
            SelectedPaymentInformation: false,
            SelectedElectronicPayment: false,
            SelectedPayInPerson: false,
            SelectedSpecialParagraph1: false,
            SelectedSpecialParagraph2: false,
            ...information
        }
    },
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Select Electronic Payment', async () => {
            const electronicPayment = canvas.getByRole('button', {
                name: information.ElectronicPayment
            });
            await userEvent.click(electronicPayment);
        });
        await step('Click Save', async () => {
            const saveButton = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(saveButton);
        });
    }
};

export const TestReset: Story = {
    args: {
        defaultValues: {
            SelectedPaymentInformation: false,
            SelectedElectronicPayment: false,
            SelectedPayInPerson: false,
            SelectedSpecialParagraph1: false,
            SelectedSpecialParagraph2: false,
            ...information
        }
    },
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Select Electronic Payment', async () => {
            const electronicPayment = canvas.getByRole('button', {
                name: information.ElectronicPayment
            });
            await userEvent.click(electronicPayment);
        });
        await step('Click Save', async () => {
            const resetButton = canvas.getByRole('button', { name: /reset/i });
            await userEvent.click(resetButton);
        });
    }
};
