import type { Meta, StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import React from 'react';
import Page from '../Edit';
import { reactRouterParameters } from 'storybook-addon-remix-react-router';
import { CoPlaintiffRoutePath } from '../routes';
import { sleep } from '../../../../app/utilities/test_utilities/sleep';
import Title from '../../../../components/layout/Title';
import { useSuitReferenceStore } from '../../../../app/stores/suitReferenceStore/store';

const Template = (args: { isView: boolean}) => {
    const { coPlaintiffStore } = useSuitReferenceStore();
    coPlaintiffStore.setView(args.isView); 
    return (
        <>
            <Page />
        </>
    );
};

const meta = {
    title: 'Pages/Reference/CoPlaintiffs/Page',
    component: Template
};

export default meta;
type Story = StoryObj<typeof meta>;

export const Primary: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '181784603' }
            },
            routing: { path: CoPlaintiffRoutePath.EditCoPlaintiff }
        })
    },
    args: {
        isView: true
    },
};
export const Edit: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '181784603' }
            },
            routing: { path: CoPlaintiffRoutePath.EditCoPlaintiff }
        })
    },
    args: {
        isView: false
    },

};