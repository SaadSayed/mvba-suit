import type { Meta, StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import React from 'react';
import Page from '../';
import { reactRouterParameters } from 'storybook-addon-remix-react-router';
import { useStore } from '../../../../../app/stores/store';
import { sleep } from '../../../../../app/utilities/test_utilities/sleep';
import Title from '../../../../../components/layout/Title';
import { BankruptcyDebtorOtherBusinessNamesRoutes } from '../../routes';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';

const Template = (args: { isView: boolean }) => {
    const { userStore } = useStore();
    const { debtorsOtherBusinessNamesStore } = useBankruptcyCaseStore();
    userStore.mockPermissions({
        canChangeLookupData: true,
        isAdmin: true,
        canChangeBankruptcies: true
    });
    debtorsOtherBusinessNamesStore.setView(args.isView);

    return (
        <>
            <Page />
        </>
    );
};

const meta = {
    title: 'Pages/Bankruptcy/BankruptcyOtherBusinessNames/Page',
    component: Template
};

export default meta;
type Story = StoryObj<typeof meta>;

export const View: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '188285098' }
            },
            routing: { path: BankruptcyDebtorOtherBusinessNamesRoutes.View }
        })
    },
    args: {
        isView: true
    },
    decorators: [
        (Story: any) => {
            return <Story />;
        }
    ]
};

export const Edit: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '188285098' }
            },
            routing: { path: BankruptcyDebtorOtherBusinessNamesRoutes.View }
        })
    },
    args: {
        isView: false
    },
    decorators: [
        (Story: any) => {
            return <Story />;
        }
    ]
};
