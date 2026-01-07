import List from "../List"
import type { StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import { Story } from '../../../../components/Form/Address/tests/Country.stories';
import { reactRouterParameters } from 'storybook-addon-remix-react-router';
import { BankruptcyParticipantRoutes } from "../routes";

const meta = {
    title: 'Pages/Bankruptcy/Participants/List',
    component: List
}
export default meta;
type Story = StoryObj<typeof meta>;

export const TestCardView: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '145701560' }
            },
            routing: { path: BankruptcyParticipantRoutes.List }
        })
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Select Card Button', async () => {
            const card = canvas.getByTestId('card-view-button');
            await userEvent.click(card);
        });
    }
};
export const TestGridView: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '145701560' }
            },
            routing: { path: BankruptcyParticipantRoutes.List }
        })
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Select Card Button', async () => {
            const card = canvas.getByTestId('table-view-button');
            await userEvent.click(card);
        });
    }
};
