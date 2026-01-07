import type { StoryObj } from '@storybook/react-vite';
import List from '../index';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import { useStore } from '../../../../app/stores/store';

const meta = {
    title: 'Pages/Reference/Newspaper/List',
    component: List,
    //tags: ['autodocs'],
    parameters: {
        layout: 'fullscreen'
    }
};

export default meta;
type Story = StoryObj<typeof meta>;

export const EditPermission: Story = {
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
export const ViewOnlyPermission = {
    decorators: [
        (Story: any) => {
            const { userStore } = useStore();
            userStore.mockPermissions({
                canChangeLookupData: false,
                isAdmin: false
            });
     
            return <Story />;
        }
    ]
};
export const TestCardView: Story = {
    decorators: [
        (Story: any) => {
            const { userStore } = useStore();
            userStore.mockPermissions({
                canChangeLookupData: true,
                isAdmin: true
            });

            return <Story />;
        }
    ],
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Select Card Button', async () => {
            const card = canvas.getByTestId('card-view-button');
            await userEvent.click(card);
        });
    }
};
export const TestGridView: Story = {
    decorators: [
        (Story: any) => {
            const { userStore } = useStore();
            userStore.mockPermissions({
                canChangeLookupData: true,
                isAdmin: true
            });

            return <Story />;
        }
    ],
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Select Card Button', async () => {
            const card = canvas.getByTestId('table-view-button');
            await userEvent.click(card);
        });
    }
};
