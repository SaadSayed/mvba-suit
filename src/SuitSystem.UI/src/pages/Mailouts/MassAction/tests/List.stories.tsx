import type { StoryObj } from '@storybook/react-vite';
import List from '../index';

const meta = {
    title: 'Pages/Mailouts/MassAction/List',
    component: List
};
export default meta;
type Story = StoryObj<typeof List>;

export const Primary: Story = {
    args: {}
};
