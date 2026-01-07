import { Meta, StoryObj } from '@storybook/react-vite';
import Form from '../..';
import { SaveButton } from '../SaveButton';
import * as yup from 'yup';
import React from 'react';
import useGlobalFormContext from '../../../../hooks/useFormContext';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';

const Template = () => {
    const [loading, setLoading] = React.useState(false);
    const { methods } = useGlobalFormContext();
    const validationSchema = yup
        .object()
        .shape({
            name: yup.string().required('Name is required')
        })
        .required();

    interface IForm {
        name: string;
    }
    const handleSubmit = (data: IForm) => {
        setLoading(true);
        setTimeout(() => {
            setLoading(false);
        }, 2000);
        methods?.reset();
    };

    return (
        <Form.Context
            validation={validationSchema}
            defaultValues={{ name: '' }}
        >
            <Form.InputContainer>
                <Form.TextBox name="name" label="Name" />
                <Form.ButtonContainer>
                    <SaveButton isLoading={loading} onSubmit={handleSubmit} />
                </Form.ButtonContainer>
            </Form.InputContainer>
        </Form.Context>
    );
};

const meta: Meta<typeof Template> = {
    title: 'Components/Buttons/SaveButton',
    component: Template
};

export default meta;
type Story = StoryObj<typeof Template>;

export const Default: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step(
            'Verify the save button is not disabled if the form is dirty',
            async () => {
                const nameInput = canvas.getByLabelText('Name');
                await userEvent.type(nameInput, 'Dirty the form');
                const button = canvas.getByRole('button', { name: /Save/i });
                expect(button).not.toBeDisabled();
            }
        );

        await step(
            "Verify the save button is disabled when it's loading",
            async () => {
                const button = canvas.getByRole('button', { name: /Save/i });
                await userEvent.click(button);
                const afterClick = canvas.getByRole('button', {
                    name: /Save/i
                });
                expect(afterClick).toBeDisabled();
            }
        );
    }
};
