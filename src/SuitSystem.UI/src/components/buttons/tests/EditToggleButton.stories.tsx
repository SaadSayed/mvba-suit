import type { Meta, StoryObj } from '@storybook/react-vite';
import EditToggleButton from '../EditToggleButton';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import React from 'react';

const Template = (args: { isView: boolean }) => {
    const [isView, setView] = React.useState(args.isView);
    const getIsView = () => {
        return isView;
    }

    const toggleView = () => {
        setView(!isView);
    }
    return (
        <>
            <EditToggleButton isView={getIsView} toggleView={toggleView} />
        </>
    );
};

const meta = {
    title: 'Components/Buttons/EditToggleButton',
    component: Template
};

export default meta;
type Story = StoryObj<typeof meta>;
export const EditOff: Story = {
    args: {
        isView: false
    }
};
export const EditOn: Story = {
    args: {
        isView: true
    }
};

export const TestToggle: Story = {
    args: {
        isView: false
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Click Edit Toggle Button', async () => {
            const editToggle = canvas.getByTestId('edit-toggle-button');
            await userEvent.click(editToggle);
        });
        await step('Click Edit Toggle Button Again', async () => {
            const editToggle = canvas.getByTestId('edit-toggle-button');
            await userEvent.click(editToggle);
        });
    }
};
