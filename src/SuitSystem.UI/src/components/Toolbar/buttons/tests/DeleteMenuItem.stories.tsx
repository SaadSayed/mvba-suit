import type { Meta, StoryObj } from '@storybook/react-vite';
import { DeleteMenuItem } from '../DeleteMenuItem';

const meta: Meta<typeof DeleteMenuItem> = {
    title: 'Components/Toolbar/DeleteMenuItem',
    component: DeleteMenuItem
};
export default meta;
type Story = StoryObj<typeof DeleteMenuItem>;
export const Default: Story = {
    args: {
        handleDelete: () => console.log('DeleteMenuItem clicked')
    }
};
