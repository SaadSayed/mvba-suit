import type { Meta, StoryObj } from '@storybook/react-vite';
import * as yup from 'yup';
import Form from '../../../../../../../../components/Form';
import AccountsAndTaxRecords from '..';
import { ACCOUNT_TAX_RECORDS_DEFAULTS } from '../defaults';
import { accountsAndTaxRecordsValidation } from '../validation';

const validation = yup
    .object({
        ...accountsAndTaxRecordsValidation
    })
    .required();

const Template = () => {
    return (
        <>
            <Form.Context
                defaultValues={ACCOUNT_TAX_RECORDS_DEFAULTS}
                validation={validation}
            >
                <Form.InputContainer>
                    <AccountsAndTaxRecords />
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
    title: 'Pages/Mailouts/LetterTemplates/AccountsAndTaxRecords',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Primary: Story = {};
