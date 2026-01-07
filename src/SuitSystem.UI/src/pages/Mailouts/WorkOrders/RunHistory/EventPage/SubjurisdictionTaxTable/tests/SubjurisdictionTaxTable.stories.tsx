import React from 'react';
import SubTaxTable from '..';
import { Meta, StoryObj } from '@storybook/react-vite';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { RoutePath } from '../../../../../routes';

type Story = StoryObj<typeof SubTaxTable>;
const meta: Meta<typeof SubTaxTable> = {
    title: 'Pages/Mailouts/WorkOrders/EventHistory/SubjurisdictionTaxTable',
    component: SubTaxTable
};
export default meta;

export const Primary: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: {
                    workOrderEventId: 'L141AD3E',
                    id: 'L141AD_20230710_1130'
                }
            },
            routing: { path: RoutePath.WorkOrderEventSubjurisdictionTaxTable }
        })
    }
};
