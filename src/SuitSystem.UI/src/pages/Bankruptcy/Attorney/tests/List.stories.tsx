import type { StoryObj } from '@storybook/react-vite';
import List from '../List'
import { userEvent, within } from 'storybook/test';
import { Story } from '../../../../components/Form/Address/tests/Country.stories';
import { useStore } from '../../../../app/stores/store';
import { reactRouterParameters } from 'storybook-addon-remix-react-router';
import { BankruptcyAttorneysRoutes } from '../routes';

const meta = {
    title: 'Pages/Bankruptcy/Attorney/List',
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
            routing: { path: BankruptcyAttorneysRoutes.List }
        })
    },
    decorators: [
        (Story: any) => {
            const { userStore } = useStore();
            userStore.mockPermissions({
                canChangeLookupData: true,
                isAdmin: true
            });

            return <Story />;
        }
    ]
};

export const TestCardView: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '145701560' }
            },
            routing: { path: BankruptcyAttorneysRoutes.List }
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
            routing: { path: BankruptcyAttorneysRoutes.List }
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
