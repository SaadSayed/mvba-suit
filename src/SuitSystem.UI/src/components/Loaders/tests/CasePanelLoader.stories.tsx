import type { Meta, StoryObj } from '@storybook/react-vite';
import CasePanelLoader from '../pageTypes/CasePanelLoader';
const meta = {
    title: 'Components/Loaders/CasePanelLoader',
    component: CasePanelLoader
};
export default meta;
type Story = StoryObj<typeof CasePanelLoader>;

export const Card: Story = {
    args: {}
};
