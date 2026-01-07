import type { Meta, StoryObj } from '@storybook/react-vite';
import * as yup from 'yup';
import Form from '../..';
import { validateSelect } from '../../validateSchema';
import Debug from 'debug';
const log = Debug('stories:MonthSelector');

const Template = (args: { month: string}) => {
    const validationSchema = yup
        .object({
            Month: validateSelect()
        })
        .required();
    type FormData = yup.Asserts<typeof validationSchema>
    type FormNames = keyof FormData;
    const defaultValues: FormData = {
        Month: args.month
    };

    const onSubmit = (data: FormData) => {
        log('submit: ', data);
    };

    return (
        <Form.Context<FormData>
            defaultValues={defaultValues}
            validation={validationSchema}
        >
            <Form.InputContainer>
                <Form.MonthSelector<FormNames>
                    name="Month"
                    label="Month"   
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
    title: 'Components/Forms/MonthSelector',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Default: Story = {
    args: {
       month: '12'
    }
};
export const NoDefault: Story = {
    args: {
        month: ''
    }
};
