import React from 'react';
import EventDetails from '../';
import { Meta, StoryObj } from '@storybook/react-vite';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { RoutePath } from '../../../../../routes';
import { userEvent, waitFor, within } from 'storybook/test';
import { sleep } from '../../../../../../../app/utilities/test_utilities/sleep';
import Title from '../../../../../../../components/layout/Title';

const Template = () => {
    return (<>
        <EventDetails />
    </>)
}


type Story = StoryObj<typeof EventDetails>;
const meta: Meta<typeof EventDetails> = {
    title: 'Pages/Mailouts/WorkOrders/EventHistory/EventDetails',
    component: Template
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
            routing: { path: RoutePath.WorkOrderEventDetails }
        })
    }
};