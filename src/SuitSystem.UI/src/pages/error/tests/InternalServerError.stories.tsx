import { StoryObj } from '@storybook/react-vite';
import InternalServerError from '../InternalServerError';

const meta = {
    title: 'Pages/Error/InternalServerError',
    component: InternalServerError
};
export default meta;
type Story = StoryObj<typeof InternalServerError>;

export const Default: Story = {};
