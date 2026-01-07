import React from 'react';
import { Meta, StoryObj } from '@storybook/react-vite';
import Menu from '../ReportsMenu';
import NavBarWrapper from '../NavBarWrapper';

const Template = () => {
    return (
        <NavBarWrapper>
            <Menu />
        </NavBarWrapper>
    );
};

const meta: Meta<typeof Template> = {
    title: 'Components/Menu/ReportMenu',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;
export const Primary: Story = {};
