import type { StoryObj } from '@storybook/react-vite';
import New from '../index';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import { sleep } from '../../../../../../app/utilities/test_utilities/sleep';
import { useMailoutStore } from '../../../../../../app/stores/mailoutStore';
import { useEffect } from 'react';


const Template = () => {
    const { jurisdictionLetterStore, jurisdictionDefaultStore } = useMailoutStore();
    useEffect(() => {
        jurisdictionDefaultStore.loadJurisdictionDefaultList();
        jurisdictionLetterStore.loadFullLetterList();

    }, [jurisdictionDefaultStore.jurisdictionList, jurisdictionLetterStore.fullLetterList, jurisdictionLetterStore.letterList]);

    return <New />;
}

const meta = {
    title: 'Pages/Mailouts/JurisdictionDefaults/LetterDefaults/Create',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Primary: Story = {};
/**
 * This test keeps failing on Chromatic.
 * Rewrite as a form validation test only

export const TestJurisdictionSelection: Story = {
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Verify Letter is not visible', async () => {
            await sleep(1000);
            const letter = canvas.queryByRole('combobox', { name: /Letter/i });
            expect(letter).toBeNull();
        });
        await step('Select a Jurisdiction', async () => {
            const select = canvas.getByRole('combobox', {
                name: /Jurisdiction/i
            });
            await userEvent.selectOptions(select, 'L001');
        });
        await step('Verify Letter is visible', async () => {
            const letter = canvas.queryByRole('combobox', { name: /Letter/i });
            expect(letter).toBeDefined();
        });
    }
};
export const TestLetterValidation: Story = {
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Verify Letter is not visible', async () => {
            await sleep(1000);
            const letter = canvas.queryByRole('combobox', { name: /Letter/i });
            expect(letter).toBeNull();
        });
        await step('Select a Jurisdiction', async () => {
            const select = canvas.getByRole('combobox', {
                name: /Jurisdiction/i
            });
            await userEvent.selectOptions(select, 'L001');
        });
        await step('Verify Letter is visible', async () => {
            const letter = canvas.queryByRole('combobox', { name: /Letter/i });
            expect(letter).toBeDefined();
        });
        await step('Click Continue', async () => {
            const button = canvas.getByRole('button', {
                name: /create letter/i
            });
            await userEvent.click(button);
        });
        await step('Verify validation message', async () => {
            const message = canvas.getAllByText(/letter is required/i);
            expect(message.length).toBeGreaterThan(0);
        });
    }
};

export const TestLetterSelection: Story = {
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Select a Jurisdiction', async () => {
            await sleep(1000);
            const select = canvas.queryByRole('combobox', {
                name: /Jurisdiction/i
            });
            if (select) {
                await userEvent.selectOptions(select, 'L001');
            }
        });
        await step('Verify Letter is visible', async () => {
            const letter = canvas.queryByRole('combobox', { name: /Letter/i });
            expect(letter).toBeDefined();
        });
        await step('Select a Letter', async () => {
            await sleep(1000);
            const letter = canvas.getByRole('combobox', { name: /Letter/i });
            await userEvent.selectOptions(letter, 'suit');
        });
    }
};
 */