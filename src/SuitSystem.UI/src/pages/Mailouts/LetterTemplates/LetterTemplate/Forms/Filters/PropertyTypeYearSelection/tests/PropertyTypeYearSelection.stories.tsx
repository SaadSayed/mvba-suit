import { expect } from 'storybook/test';
import type { Meta, StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import * as yup from 'yup';
import React from 'react';
import Form from '../../../../../../../../components/Form';
import PropertyTypeYearSelection from '../index';
import { contraintsValidation } from '../validation';
import { CONSTRAINTS_DEFAULTS } from '../defaults';
import { CONSTRAINTS_FORM_NAMES } from '../constants';

const validation = yup
    .object()
    .shape({
        ...contraintsValidation
    })
    .required();
interface FormData extends yup.Asserts<typeof validation> {}

const Template = () => {
    return (
        <>
            <Form.Context<FormData>
                defaultValues={CONSTRAINTS_DEFAULTS}
                validation={validation}
            >
                <Form.InputContainer>
                    <PropertyTypeYearSelection />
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
    title: 'Pages/Mailouts/LetterTemplates/PropertyTypeYearSelection',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Primary: Story = {};
