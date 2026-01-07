import type { Meta, StoryObj } from '@storybook/react-vite';
import List from '../index';
import { userEvent, within } from 'storybook/test';
import { useStore } from '../../../../../app/stores/store';

const meta = {
    title: 'Pages/Reference/PacerNames/List',
    component: List
};

export default meta;
type Story = StoryObj<typeof meta>;

export const View = {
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