import type { StoryObj } from '@storybook/react-vite';
import Filter from '../index';
import { logRoles, within } from 'storybook/test';
import { sleep } from '../../../../../../app/utilities/test_utilities/sleep';

const meta = {
    title: 'Pages/Mailouts/WorkOrders/List/SearchFilter',
    component: Filter
};
export default meta;
type Story = StoryObj<typeof Filter>;

export const Primary: Story = {
    args: {}
};

export const TestFilerButtonOpen: Story = {
    args: {},
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Click Filter Button', async () => {
            const filterButton = canvas.getByTestId('filter-button');
            filterButton?.click();
        });
    }
}