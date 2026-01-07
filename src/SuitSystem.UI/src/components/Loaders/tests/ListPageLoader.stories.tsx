import type { Meta, StoryObj } from '@storybook/react-vite';
import { ListPageLoader } from '../PageLoader';
const meta = {
    title: 'Components/Loaders/ListPageLoader',
    component: ListPageLoader
};
export default meta;
type Story = StoryObj<typeof ListPageLoader>;

export const List: Story = {
    args: {}
};
