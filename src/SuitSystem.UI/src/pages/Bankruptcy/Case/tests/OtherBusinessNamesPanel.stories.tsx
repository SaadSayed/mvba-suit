import OtherBusinessNames from '../Panels/OtherBusinessNames';
import type { StoryObj } from '@storybook/react-vite';
import { reactRouterParameters } from 'storybook-addon-remix-react-router';
import { BankruptcyRoutes } from '../../routes';

const meta = {
    title: 'Pages/Bankruptcy/Case/Panels/OtherBusinessNamesPanel',
    component: OtherBusinessNames
};
export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '145701560' }
            },
            routing: { path: BankruptcyRoutes.Case }
        })
    }
};
