import { Meta, StoryObj } from '@storybook/react-vite';
import { Money } from '../Money';

type Story = StoryObj<typeof Money>;
const meta: Meta<typeof Money> = {
    title: 'components/typography/Money',
    component: Money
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
