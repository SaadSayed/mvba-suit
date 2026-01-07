import React from 'react';
import WorkOrder from '../';
import { Meta, StoryObj } from '@storybook/react-vite';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { RoutePath } from '../../../routes';

type Story = StoryObj<typeof WorkOrder>;
const meta: Meta<typeof WorkOrder> = {
    title: 'Pages/Mailouts/WorkOrders/Form',
    component: WorkOrder
};
export default meta;

export const WorkOrderTemplate: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '42', id2: '43' }
            },
            routing: { path: RoutePath.EditWorkOrder }
        })
    }
};
