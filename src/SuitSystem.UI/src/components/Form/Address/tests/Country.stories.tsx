import { Meta, StoryObj } from '@storybook/react-vite';
import Form from '../..';
import * as yup from 'yup';

const Template = () => {
    const validation = yup
        .object({
            Country: yup.string().required('Required')
        })
        .required();

    return (
        <Form.Context validation={validation} defaultValues={{ Country: '' }}>
            <Form.InputContainer>
                <Form.Country />
            </Form.InputContainer>
        </Form.Context>
    );
};

const meta: Meta<typeof Template> = {
    title: 'Components/Forms/Address/Country',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Story: Story = {};
