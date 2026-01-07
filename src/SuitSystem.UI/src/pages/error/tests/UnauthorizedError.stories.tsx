import { Meta, StoryObj } from '@storybook/react-vite';
import UnauthorizedError from '../UnauthorizedError';

const meta: Meta = {
    title: 'Pages/Error/UnauthorizedError',
    component: UnauthorizedError
};
export default meta;
type Story = StoryObj<typeof UnauthorizedError>;

export const Default: Story = {};
