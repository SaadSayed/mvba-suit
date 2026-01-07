import type { StoryObj } from '@storybook/react-vite';
import List from '../index';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';

const meta = {
    title: 'Pages/Reference/Coplaintiffs/List',
    component: List,
    //tags: ['autodocs'],
    parameters: {
        layout: 'fullscreen'
    }
};

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {};
export const TestCardView: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Select Card Button', async () => {
            const card = canvas.getByTestId('card-view-button');
            await userEvent.click(card);
        });
    }
};
export const TestGridView: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Select Card Button', async () => {
            const card = canvas.getByTestId('table-view-button');
            await userEvent.click(card);
        });
    }
};
