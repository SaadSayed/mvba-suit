import type { Meta, StoryObj } from '@storybook/react-vite';
import { FormPageLoader } from '../PageLoader';
const meta = {
    title: 'Components/Loaders/FormPageLoader',
    component: FormPageLoader
};
export default meta;
type Story = StoryObj<typeof FormPageLoader>;

export const List: Story = {
    args: {}
};
