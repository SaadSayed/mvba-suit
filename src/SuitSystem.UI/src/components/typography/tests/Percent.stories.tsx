import { Meta, StoryObj } from '@storybook/react-vite';
import { Percent } from '../Percent';

type Story = StoryObj<typeof Percent>;
const meta: Meta<typeof Percent> = {
    title: 'components/typography/Percent',
    component: Percent
};
export default meta;


export const TestInt: Story = {
    args: {
        value: 123
    }
};
export const TestFloat: Story = {
    args: {
        value: 123.9876
    }
};
