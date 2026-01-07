import React from 'react';
import EventList from '../';
import { Meta, StoryObj } from '@storybook/react-vite';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { RoutePath } from '../../../../routes';

type Story = StoryObj<typeof EventList>;
const meta: Meta<typeof EventList> = {
    title: 'Pages/Mailouts/WorkOrders/EventList',
    component: EventList
};
export default meta;

export const Primary: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: 'L027AD_20240520_1244' }
            },
            routing: { path: RoutePath.WorkOrderEvents }
        })
    }
};
