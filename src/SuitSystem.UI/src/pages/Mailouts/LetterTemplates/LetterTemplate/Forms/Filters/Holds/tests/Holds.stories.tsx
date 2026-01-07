import type { Meta, StoryObj } from '@storybook/react-vite';
import * as yup from 'yup';
import Form from '../../../../../../../../components/Form';
import Holds from '..';
import { holdsValidation } from '../validation';

const validation = yup
    .object()
    .shape({
        ...holdsValidation
    })
    .required();
interface FormData extends yup.Asserts<typeof validation> {}

const Template = (args: {
    defaultValues: {
        Holds: string[];
    };
}) => {
    return (
        <>
            <Form.Context<FormData>
                defaultValues={args.defaultValues}
                validation={validation}
            >
                <Form.InputContainer>
                    <Holds />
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
    title: 'Pages/Mailouts/LetterTemplates/Holds',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Primary: Story = {
    args: {
        defaultValues: {
            Holds: []
        }
    }
};
export const WithDefaultValues: Story = {
    args: {
        defaultValues: {
            Holds: ['PayoutAgreement', 'Exempt']
        }
    }
};

export const Errors: Story = {
    args: {
        defaultValues: {
            Holds: ['PayoutAgreement', 'Exempt', 'Small Home']
        }
    }
};
