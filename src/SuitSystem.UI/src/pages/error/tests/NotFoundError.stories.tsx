import { StoryObj } from '@storybook/react-vite';
import NotFoundError from '../NotFoundError';

const meta = {
    title: 'Pages/Error/NotFoundError',
    component: NotFoundError
};
export default meta;
type Story = StoryObj<typeof NotFoundError>;

export const Default: Story = {};
