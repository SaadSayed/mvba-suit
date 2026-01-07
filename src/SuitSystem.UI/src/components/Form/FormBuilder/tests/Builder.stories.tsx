import { Meta, StoryObj } from '@storybook/react-vite';
import Builder from '../Builder';

const builder: Meta<typeof Builder> = {
    title: 'Components/Forms/Builder/Inputs',
    component: Builder
};
export default builder;
type Story = StoryObj<typeof Builder>;

export const InputDefaults: Story = {
    args: {
        inputs: [
            {
                //component; 'input',
                label: 'First Name',
                name: 'firstName',
                defaultValue: 'John',
                validation: 'required'
            },
            {
                // component: 'input',
                label: 'Last Name',
                name: 'lastName',
                defaultValue: 'Doe',
                validation: 'required'
            },
            {
                //component: 'email',
                label: 'Email',
                name: 'email',
                defaultValue: '',
                validation: 'required'
            }
        ],
        onSubmit: (data) => console.log(data)
    }
};
