import React, { useEffect } from 'react';
import WorkOrdersSetup from '../';
import { Meta, StoryObj } from '@storybook/react-vite';
import { reactRouterParameters } from 'storybook-addon-remix-react-router';
import { RoutePath } from '../../../../routes';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import { sleep } from '../../../../../../app/utilities/test_utilities/sleep';
import { useMailoutStore } from '../../../../../../app/stores/mailoutStore';


const Template = () => {
    const { jurisdictionDefaultStore } = useMailoutStore();

    // Trigger the initial load once on mount to avoid race conditions
    useEffect(() => {
        jurisdictionDefaultStore.loadJurisdictionDefaultList();
    }, []);

    return <WorkOrdersSetup />;
};

type Story = StoryObj<typeof Template>;
const meta: Meta<typeof Template> = {
    title: 'Pages/Mailouts/WorkOrders/WorkOrdersSetup',
    component: Template
};
export default meta;



export const Primary: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {},
            routing: { path: RoutePath.SetupWorkOrder }
        })
    }
};
export const TestJurisdictionSelection: Story = {
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Wait for Jurisdiction list to render', async () => {
            await canvas.findByRole('combobox', { name: /Jurisdiction/i });
        });
        await step('Verify Letter is not visible initially', async () => {
            const letter = canvas.queryByRole('combobox', { name: /Letter/i });
            expect(letter).toBeNull();
        });
        await step('Select a Jurisdiction', async () => {
            const select = await canvas.findByRole('combobox', { name: /Jurisdiction/i });
            // Wait until options are populated (use a known label from mocks)
            await canvas.findByRole('option', { name: /Anderson County/i });
            await userEvent.selectOptions(select, 'L001');
        });
        await step('Wait for Letter list to appear', async () => {
            const letter = await canvas.findByRole('combobox', { name: /Letter/i });
            expect(letter).toBeDefined();
        });
    }
};
export const TestLetterValidation: Story = {
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Wait for Jurisdiction list to render', async () => {
            await canvas.findByRole('combobox', { name: /Jurisdiction/i });
        });
        await step('Verify Letter is not visible initially', async () => {
            const letter = canvas.queryByRole('combobox', { name: /Letter/i });
            expect(letter).toBeNull();
        });
        await step('Select a Jurisdiction', async () => {
            const select = await canvas.findByRole('combobox', { name: /Jurisdiction/i });
            await canvas.findByRole('option', { name: /Anderson County/i });
            await userEvent.selectOptions(select, 'L001');
        });
        await step('Wait for Letter list to appear', async () => {
            const letter = await canvas.findByRole('combobox', { name: /Letter/i });
            expect(letter).toBeDefined();
        });
        await step('Click Continue', async () => {
            const button = canvas.getByRole('button', {
                name: /create work order/i
            });
            await userEvent.click(button);
        });
        await step('Verify validation message', async () => {
            const message = await canvas.findAllByText(/letter is required/i);
            expect(message.length).toBeGreaterThan(0);
        });
    }
};
export const TestLetterSelection: Story = {
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Wait for Jurisdiction list to render', async () => {
            await canvas.findByRole('combobox', { name: /Jurisdiction/i });
        });
        await step('Select a Jurisdiction with letters', async () => {
            const select = await canvas.findByRole('combobox', { name: /Jurisdiction/i });
            // The letter mocks are for JurisdictionDefaultId "L014" (Bell Co Tax Appr Dist)
            await canvas.findByRole('option', { name: /Bell Co Tax Appr Dist/i });
            await userEvent.selectOptions(select, 'L014');
        });
        await step('Wait for Letter list to appear', async () => {
            const letter = await canvas.findByRole('combobox', { name: /Letter/i });
            expect(letter).toBeDefined();
        });
        await step('Select a Letter', async () => {
            const letter = await canvas.findByRole('combobox', { name: /Letter/i });
            // Ensure letter options are populated for L014 (expect "Final")
            await canvas.findByRole('option', { name: /Final/i });
            await userEvent.selectOptions(letter, 'L014_final');
        });
    }
};
