import { expect, logRoles, queryByAttribute } from 'storybook/test';
import type { Meta, StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import * as yup from 'yup';
import React from 'react';
import Form from '../../../../../../../../components/Form';
import { PROPERTY_TYPE_DEFAULTS } from '../defaults';
import PropertyTypes from '..';
import { propertyTypesValidation } from '../validation';
import { IListOption } from '../../../../../../../../app/interfaces/IListOption';
import { log } from 'console';

const validation = yup.object({
    ...propertyTypesValidation
});
interface FormData extends yup.Asserts<typeof validation> {}

const Template = (args: { defaultValues: FormData }) => {
    return (
        <>
            <Form.Context<FormData>
                defaultValues={args.defaultValues}
                validation={validation}
            >
                <Form.InputContainer>
                    <PropertyTypes />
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
    title: 'Pages/Mailouts/LetterTemplates/PropertyTypes',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Primary: Story = {
    args: {
        defaultValues: PROPERTY_TYPE_DEFAULTS
    }
};
export const WithDefaultValues: Story = {
    args: {
        defaultValues: {
            PropertyTypes: ['mobilehome', 'unknown']
        }
    }
};
export const Errors: Story = {
    args: {
        defaultValues: {
            PropertyTypes: [
                'mobilehome',
                'unknown',
                'yacht',
                'private jet',
                'tree farm'
            ]
        }
    }
};

