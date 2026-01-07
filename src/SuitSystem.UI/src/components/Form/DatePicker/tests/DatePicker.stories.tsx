import type { Meta, StoryObj } from '@storybook/react-vite';
import * as yup from 'yup';
import Debug from 'debug';
const log = Debug('stories:DatePicker');
import Form from '../..';

const Template = (args: any) => {
    const onSubmit = (data: any) => {
        log('submit: ', data);
    };

    // Set Default state for the form.
    const getDefaults = (label: string) => {
        if (label === 'Date:') {
            return {
                Date: new Date('2022-11-04T07:00:00.000Z')
            };
        }
        return {
            Date: ''
        };
    };

    const validationSchema = yup
        .object()
        .shape({
            Date: yup.string().required('A date is required.')
        })
        .required();

    const defaultValues: any = getDefaults('');

    return (
        <>
            <Form.Context
                defaultValues={defaultValues}
                validation={validationSchema}
            >
                <Form.InputContainer>
                    <Form.DatePicker {...args} />
                </Form.InputContainer>
                <Form.ButtonContainer>
                    <Form.SaveButton onSubmit={onSubmit} isLoading={false} />
                </Form.ButtonContainer>
            </Form.Context>
        </>
    );
};

const meta: Meta<typeof Template> = {
    title: 'Components/Forms/DatePicker',
    component: Template,
    tags: ['autodocs']
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Primary: Story = {
    args: {
        name: 'Date',
        label: 'Select Date:'
    }
};

export const Default: Story = {
    args: {
        name: 'Date',
        label: 'Date:'
    }
};
