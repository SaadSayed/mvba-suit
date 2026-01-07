import { Meta, StoryObj } from '@storybook/react-vite';
import { Number } from '../Number';

type Story = StoryObj<typeof Number>;
const meta: Meta<typeof Number> = {
    title: 'components/typography/Number',
    component: Number
};
export default meta;

export const TestString: Story = {
    args: {
        value: '123456'
    }
};
export const TestInt: Story = {
    args: {
        value: 123456
    }
};
export const TestFloat: Story = {
    args: {
        value: 123456.9876
    }
};
export const TestFloatString: Story = {
    args: {
        value: '123456.9876'
    }
};
