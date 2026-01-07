import React from 'react';
import type { Meta, StoryObj } from '@storybook/react-vite';
import BankruptcyMenu from '../BankruptcyMenu';
import NavBarWrapper from '../NavBarWrapper';

const Template = () => {
    return (
        <NavBarWrapper>
            <BankruptcyMenu />
        </NavBarWrapper>
    );
};

const meta: Meta<typeof Template> = {
    title: 'Components/Menu/BankruptcyMenu',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Primary: Story = {};
