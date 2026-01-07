import type { Meta, StoryObj } from '@storybook/react-vite';
import { List } from '../BatchList';

const meta: Meta<typeof List> = {
    title: 'Components/Menu/BatchList',
    component: List
};

export default meta;
type Story = StoryObj<typeof List>;

export const ListWithActive: Story = {
    args: {
        batchList: [
            {
                Identifier: '1',
                DisplayText: 'Batch 1'
            },
            {
                Identifier: '2',
                DisplayText: 'Batch 2'
            }
        ],
        defaultId: '1'
    }
};
export const ListNoActive = {
    args: {
        batchList: [
            {
                Identifier: '1',
                DisplayText: 'Batch 1'
            },
            {
                Identifier: '2',
                DisplayText: 'Batch 2'
            }
        ],
        defaultId: ''
    }
};
