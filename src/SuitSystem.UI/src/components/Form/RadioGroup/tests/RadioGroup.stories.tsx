import { Meta, StoryObj } from '@storybook/react-vite';
import * as yup from 'yup';

import Form from '../..';
import Debug from 'debug';
const log = Debug('stories:RadioGroup');

const options = [
    { label: 'Travis', value: 'Travis' },
    { label: 'Williamson', value: 'Williamson' },
    { label: 'Hays', value: 'Hays' }
];

const Template = (args: {
    name: string;
    label: string;
    defaultValue: string;
}) => {
    const onSubmit = (data: any) => {
        log('submit: ', data);
    };

    const validationSchema = yup
        .object()
        .shape({
            County: yup.string().required('A county is required.')
        })
        .required();
    interface FormData extends yup.InferType<typeof validationSchema> {}

    const defaultValues: FormData = {
        County: args.defaultValue
    };

    return (
        <Form.Context<FormData>
            defaultValues={defaultValues}
            validation={validationSchema}
        >
            <Form.InputContainer>
                <Form.RadioGroup
                    name={args.name}
                    label={args.label}
                    list={options}
                />
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton onSubmit={onSubmit} />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </Form.Context>
    );
};

const meta: Meta<typeof Template> = {
    title: 'Components/Forms/RadioGroup',
    component: Template,
    tags: ['autodocs']
};
export default meta;
type Story = StoryObj<typeof Template>;

export const County: Story = {
    args: {
        name: 'County',
        label: 'County:',
        defaultValue: 'Travis'
    }
};
