import type { Meta, StoryObj } from '@storybook/react-vite';
import EditToggleButton from '../EditToggleButton';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import React from 'react';
import ContextButton, { ContextButtonProps } from '../../ContextMenu/ContextButton';
import { MenuItem } from '@fluentui/react-components';

const Template = (args: ContextButtonProps) => <ContextButton {...args} />;
const Menu = (
    <>
        <MenuItem>Item 1</MenuItem>
        <MenuItem>Item 2</MenuItem>
        <MenuItem>Item 3</MenuItem>
    </>
);

const meta = {
    title: 'Components/Buttons/ContextButton',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const BasicMenu: Story = {
    args: {
        menuList: Menu
    }
};
export const TestMenuToggle: Story = {
    args: {
        menuList: Menu
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Click Context Button', async () => {
            const editToggle = canvas.getByRole('button');
            await userEvent.click(editToggle);
        });
 
    }
};
