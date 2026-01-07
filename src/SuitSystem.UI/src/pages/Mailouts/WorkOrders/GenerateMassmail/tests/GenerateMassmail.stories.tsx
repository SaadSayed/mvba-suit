import React from 'react';
import GenerateMassmail from '..';
import { Meta, StoryObj } from '@storybook/react-vite';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { RoutePath } from '../../../routes';

type Story = StoryObj<typeof GenerateMassmail>;
const meta: Meta<typeof GenerateMassmail> = {
    title: 'Pages/Mailouts/WorkOrders/GenerateMassmail',
    component: GenerateMassmail
};
export default meta;

export const Primary: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: 'L027AD_20240520_1244' }
            },
            routing: { path: RoutePath.GenerateMassmail }
        })
    }
};
export const NotReady: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: 'GENERATE-RUN-TEST' }
            },
            routing: { path: RoutePath.GenerateMassmail }
        })
    }
};
