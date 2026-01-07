import type { Meta, StoryObj } from '@storybook/react-vite';
import CardPageLoader from '../pageTypes/CardLoader';
const meta = {
    title: 'Components/Loaders/CardPageLoader',
    component: CardPageLoader
};
export default meta;
type Story = StoryObj<typeof CardPageLoader>;

export const Card: Story = {
    args: {}
};
