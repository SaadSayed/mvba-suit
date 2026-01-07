import { StoryObj } from '@storybook/react-vite';
import ForbiddenError from '../ForbiddenError';

const meta = {
    title: 'Pages/Error/ForbiddenError',
    component: ForbiddenError
};
export default meta;
type Story = StoryObj<typeof ForbiddenError>;

export const Default: Story = {};
