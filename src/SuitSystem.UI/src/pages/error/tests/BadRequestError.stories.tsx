import { StoryObj } from '@storybook/react-vite';
import BadRequestError from '../BadRequestError';

const meta = {
    title: 'Pages/Error/BadRequestError',
    component: BadRequestError
};
export default meta;
type Story = StoryObj<typeof BadRequestError>;

export const Default: Story = {};
