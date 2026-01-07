import List from "../List";
import type { StoryObj } from '@storybook/react-vite';
import { reactRouterParameters } from 'storybook-addon-remix-react-router';
import { LinkedSuitsRoutes } from "../routes";

const meta = {
    title: 'Pages/Bankruptcy/LinkedSuits/Page',
    component: List,
}

export default meta;
type Story = StoryObj<typeof meta>;

export const LongList: Story = {
        parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '145701560' }
            },
            routing: { path: LinkedSuitsRoutes.List }
        })
    },
}