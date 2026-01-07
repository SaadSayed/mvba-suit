import type { StoryObj } from '@storybook/react-vite';
import List from '../../List/index';

const meta = {
    title: 'Pages/Mailouts/JurisdictionDefaults/List',
    component: List
};
export default meta;
type Story = StoryObj<typeof List>;

export const Primary: Story = {
    args: {}
};
