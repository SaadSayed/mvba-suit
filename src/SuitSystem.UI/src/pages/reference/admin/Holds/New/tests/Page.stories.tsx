import { StoryObj } from '@storybook/react-vite';
import Page from '../Page';

const Template = () => {
    return <Page loading={false} handleSubmit={async () => {}} />;
};

const meta = {
    title: 'Pages/Admin/Holds/NewForm',
    component: Template
};

export default meta;
type Story = StoryObj<typeof Template>;

export const Default: Story = {};
