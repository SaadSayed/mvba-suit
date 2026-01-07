import type { Meta, StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import React from 'react';
import Page from '../';
import { reactRouterParameters } from 'storybook-addon-remix-react-router';
import { PacerNamePath } from '../../routes';
import { useStore } from '../../../../../app/stores/store';
import { sleep } from '../../../../../app/utilities/test_utilities/sleep';
import Title from '../../../../../components/layout/Title';

const Template = () => {
    return (
        <>
            <Page />
        </>
    );
};

const meta = {
    title: 'Pages/Reference/PacerNames/Page',
    component: Template
};

export default meta;
type Story = StoryObj<typeof meta>;

export const ViewOnly: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '22306284' }
            },
            routing: { path: PacerNamePath.View }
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
export const New: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            // New is triggered when there is no id
            routing: { path: PacerNamePath.New }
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
