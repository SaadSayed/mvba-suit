import RequestForm from '../ReqeustForm';
import { Meta, StoryObj } from '@storybook/react-vite';
import { reactRouterParameters } from 'storybook-addon-remix-react-router';
import { RoutePath } from '../../../routes';
import { userEvent, within, expect } from 'storybook/test';
import { sleep } from '../../../../../app/utilities/test_utilities/sleep';

type Story = StoryObj<typeof RequestForm>;
const meta: Meta<typeof RequestForm> = {
    title: 'Pages/Mailouts/WorkOrders/GenerateMassmail/Form',
    component: RequestForm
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
export const TestRunType: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: 'L027AD_20240520_1244' }
            },
            routing: { path: RoutePath.GenerateMassmail }
        })
    }
};
