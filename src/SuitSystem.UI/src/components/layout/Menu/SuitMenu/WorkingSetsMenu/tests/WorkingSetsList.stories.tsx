import type { Meta, StoryObj } from '@storybook/react-vite';
import React from 'react';
import { List } from '../WorkingSetsList';

const meta: Meta<typeof List> = {
    title: 'Components/Menu/WorkingSetstList',
    component: List
};
export default meta;
type Story = StoryObj<typeof List>;

export const ListWithActive: Story = {
    args: {
        workingsSetsList: [
            {
                Identifier: '1',
                DisplayText: 'Working Set 1'
            },
            {
                Identifier: '2',
                DisplayText: 'Working Set 2'
            },
            {
                Identifier: '3',
                DisplayText: 'Working Set 3'
            },
            {
                Identifier: '4',
                DisplayText: 'Working Set 4'
            },
            {
                Identifier: '5',
                DisplayText: 'Working Set 5'
            },
            {
                Identifier: '6',
                DisplayText: 'Working Set 6'
            },
            {
                Identifier: '7',
                DisplayText: 'Working Set 7'
            },
            {
                Identifier: '8',
                DisplayText: 'Working Set 8'
            },
            {
                Identifier: '9',
                DisplayText: 'Working Set 9'
            },
            {
                Identifier: '10',
                DisplayText: 'Working Set 10'
            },
            {
                Identifier: '11',
                DisplayText: 'Working Set 11'
            },
            {
                Identifier: '12',
                DisplayText: 'Working Set 12'
            },
            {
                Identifier: '13',
                DisplayText: 'Working Set 13'
            },
            {
                Identifier: '14',
                DisplayText: 'Working Set 14'
            },
            {
                Identifier: '15',
                DisplayText: 'Working Set 15'
            },
            {
                Identifier: '16',
                DisplayText: 'Working Set 16'
            },
            {
                Identifier: '17',
                DisplayText: 'Working Set 17'
            },
            {
                Identifier: '18',
                DisplayText: 'Working Set 18'
            },
            {
                Identifier: '19',
                DisplayText: 'Working Set 19'
            },
            {
                Identifier: '20',
                DisplayText: 'Working Set 20'
            }
        ],
        defaultId: '1'
    }
};
export const ListNoActive: Story = {
    args: {
        workingsSetsList: [
            {
                Identifier: '1',
                DisplayText: 'Working Set 1'
            },
            {
                Identifier: '2',
                DisplayText: 'Working Set 2'
            }
        ],
        defaultId: ''
    }
};
