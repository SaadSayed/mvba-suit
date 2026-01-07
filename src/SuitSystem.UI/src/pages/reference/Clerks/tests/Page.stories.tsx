import type { Meta, StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import React from 'react';
import Page from '../Edit';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { ClerkRoutePath } from '../routes';
import { sleep } from '../../../../app/utilities/test_utilities/sleep';
import { useStore } from '../../../../app/stores/store';
import Title from '../../../../components/layout/Title';

const Template = () => {
    return (<>
        <Page />
    </>)
}

const meta = {
    title: 'Pages/Reference/Clerks/Page',
    component: Template
};

export default meta;
type Story = StoryObj<typeof meta>;

export const ViewOnly: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '3153' }
            },
            routing: { path: ClerkRoutePath.EditClerk }
        })
    },
    decorators: [
        (Story: any) => {
            const { userStore } = useStore();
            userStore.mockPermissions({
                canChangeLookupData: false,
                isAdmin: false
            });
     
            return <Story />;
        }
    ],
};
