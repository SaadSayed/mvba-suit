import { Meta, StoryObj } from '@storybook/react-vite';
import * as yup from 'yup';
import Form from '../..';
import Debug from 'debug';
import { IRHFComponentProps } from '../../interfaces';
const log = Debug('stories:TextBox');

interface ITemplate  {
    isView: boolean;
}

const Template = (args: ITemplate) => {
    const onSubmit = (data: any) => {
        log('submit: ', data);
    };

    const validationSchema = yup.object().shape({
        Name: yup.string().required('Text is required.')
    });
    type FormData = yup.Asserts<typeof validationSchema>;
    type FormNames = keyof FormData;
    const defaultValues: FormData = { Name: 'John Doe' };

    return (
        <Form.Context<FormData>
            defaultValues={defaultValues}
            validation={validationSchema}
            isView={args.isView}
        >
            <Form.InputContainer>
                <Form.TextBox<FormNames>
                    name="Name"
                    label="Name"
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
    title: 'Components/Forms/TextBox',
    component: Template,
    tags: ['autodocs']
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Edit: Story = {
    args: {

        isView: false
    }
};
export const View: Story = {
    args: {

        isView: true
    }
};
