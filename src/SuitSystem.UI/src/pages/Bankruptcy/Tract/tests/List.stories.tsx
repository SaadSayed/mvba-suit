import type { StoryObj } from '@storybook/react-vite';
import List from '../List'
import { userEvent, within } from 'storybook/test';
import { useStore } from '../../../../app/stores/store';
import { reactRouterParameters } from 'storybook-addon-remix-react-router';
import { BankruptcyTractRoutes } from '../routes';
const meta = {
    title: 'Pages/Bankruptcy/Tracts/List',
    component: List
};

export default meta;
type Story = StoryObj<typeof meta>;
export const EditPermission: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '145701560' }
            },
            routing: { path: BankruptcyTractRoutes.List }
        })
    },
    decorators: [
        (Story: any) => {
            const { userStore } = useStore();
            userStore.mockPermissions({
                canChangeLookupData: true,
                isAdmin: true
            });

            return <div><Story /></div>;
        }
    ]
};
