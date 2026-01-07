import type { Meta, StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import React from 'react';
import {Claimants} from '../Edit/forms/Claimants';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { BankruptcyTractRoutes } from '../routes';
import { sleep } from '../../../../app/utilities/test_utilities/sleep';
import { useStore } from '../../../../app/stores/store';
import Title from '../../../../components/layout/Title';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';

const Template = (args: { isView: boolean}) => {
    const { userStore } = useStore();
    const{ tractStore } = useBankruptcyCaseStore();
    userStore.mockPermissions({
        canChangeLookupData: true,
        isAdmin: true,
        canChangeBankruptcies: true,
    });
    tractStore.setView(args.isView);
    return (<>
        <Claimants />
    </>)
}

const meta = {
    title: 'Pages/Bankruptcy/Tracts/Panels/Claimants',
    component: Template
};

export default meta;
type Story = StoryObj<typeof meta>;

export const TestCardView: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                       pathParams: { id: '145701560', id2: '145795660' }
            },
               routing: { path: BankruptcyTractRoutes.View }
        })
    },
    args: {
        isView: true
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
                       pathParams: { id: '145701560', id2: '145795660' }
            },
               routing: { path: BankruptcyTractRoutes.View }
        })
    },
    args: {
        isView: true
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Select Card Button', async () => {
            const card = canvas.getByTestId('table-view-button');
            await userEvent.click(card);
        });
    }
};
