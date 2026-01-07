import type { StoryObj } from '@storybook/react-vite';
import React from 'react';
import * as yup from 'yup';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import Form from '../../../../../../../components/Form';
import { paymentValidation } from '../validation';

import Payment from '..';
import { PAYMENT_FORM_DEFAULTS } from '../PAYMENT_FORM_DEFAULTS';

const ContactForm = () => {
    const validation = yup
        .object()
        .shape({
            ...paymentValidation
        })
        .required();

    return (
        <>
            <Form.Context
                validation={validation}
                defaultValues={PAYMENT_FORM_DEFAULTS}
            >
                <Form.InputContainer>
                    <Payment />
                </Form.InputContainer>
                <Form.ButtonContainer>
                    <Form.SaveButton onSubmit={(data) => console.log(data)} />
                    <Form.ResetButton />
                </Form.ButtonContainer>
            </Form.Context>
        </>
    );
};
const meta = {
    title: 'Pages/Mailouts/JurisdictionDefaults/DefaultSettings/PaymentForm',
    component: ContactForm
};
export default meta;
type Story = StoryObj<typeof ContactForm>;

export const Primary: Story = {
    args: {}
};
