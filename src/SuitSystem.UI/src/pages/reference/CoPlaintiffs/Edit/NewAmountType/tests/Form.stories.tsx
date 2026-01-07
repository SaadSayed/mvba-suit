import { StoryObj } from '@storybook/react-vite';
import Form from '../../../../../../components/Form';
import AmountTypeForm from '../AmountTypeForm';
import { defaultValues, validation } from '../validation';

const Template = () => {
    return (
        <Form.Context defaultValues={defaultValues} validation={validation}>
            <AmountTypeForm />
            <Form.ButtonContainer>
                <Form.SaveButton
                    text="Save"
                    isLoading={false}
                    onSubmit={(data) => console.log('handleSubmit', data)}
                />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </Form.Context>
    );
};

const meta = {
    title: 'Pages/Reference/CoPlaintiffs/Components/AmountTypeForm',
    component: Template
};

export default meta;
type Story = StoryObj<typeof Template>;

export const Default: Story = {};
