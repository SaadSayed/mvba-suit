import { Meta, StoryObj } from '@storybook/react-vite';
import * as yup from 'yup';
import Form from '../index';

const meta: Meta<typeof Form.Context> = {
    title: 'Components/Forms/FormContext',
    component: Form.Context,
    subcomponents: {
        Input: Form.Input
    },
    tags: ['autodocs']
};
export default meta;
type Story = StoryObj<typeof Form.Context>;

export const Context: Story = {
    render: () => {
        /**
         * Create Validation Schema Object
         * NOTE: Many form components have default validation objects.
         */
        const validation = yup
            .object({
                Name: yup.string().required(),
                // Use Form Defaults
                ...Form.emailValidation,
                ...Form.phoneValidation,
                ...Form.addressValidation
            })
            .required();

        // Use the validation object to create the default form type
        type IFormData = yup.Asserts<typeof validation>;

        /**
         * Create Default Values Object
         * Use 'IFormData' type to ensure the default values object matches the validation object.
         */
        const defaultValues: IFormData = {
            Name: '',
            Email: '',
            PhoneNumber: '',
            PhoneExtension: '',
            CareOf: '',
            Street: '',
            City: '',
            State: '',
            ZipCode: '',
            ZipPlus: ''
        };
        /**
         * Pass defaultValues and validation to the Form.Context component.
         * This setup will provide global access to the form state.
         */
        return (
            <>
                <Form.Context<IFormData>
                    defaultValues={defaultValues}
                    validation={validation}
                >
                    <Form.InputContainer>
                        <Form.SubHeading text="Form Context Example" />
                        <Form.Spacer />

                        <Form.Input name="Name" label="Name" />
                        <Form.Email />
                        <Form.PhoneWithExtension />
                        <Form.Spacer />

                        <Form.Address />

                        <div style={{ height: '150px' }} />
                    </Form.InputContainer>
                    <Form.ButtonContainer>
                        <Form.SaveButton
                            onSubmit={(data) => {
                                console.log(data);
                            }}
                        />
                        <Form.ResetButton />
                    </Form.ButtonContainer>
                </Form.Context>
            </>
        );
    }
};
