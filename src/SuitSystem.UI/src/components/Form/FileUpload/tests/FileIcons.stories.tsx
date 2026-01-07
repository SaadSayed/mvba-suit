import React from 'react';
import { Meta, StoryObj } from '@storybook/react-vite';
import FileIcon from '../FileIcon';

const meta: Meta<typeof FileIcon> = {
    title: 'Components/FileIcon',
    component: FileIcon
};
export default meta;
type Story = StoryObj<typeof FileIcon>;

export const Word: Story = {
    args: {
        file: new File(['file'], 'legal-bried.docx')
    }
};
export const Excel: Story = {
    args: {
        file: new File(['file'], 'budget.xlsx')
    }
};
export const PowerPoint: Story = {
    args: {
        file: new File(['file'], 'litigation-case-presentation.pptx')
    }
};
export const PDF: Story = {
    args: {
        file: new File(['file'], 'litigation-law-101.pdf')
    }
};
export const JPEG: Story = {
    args: {
        file: new File(['file'], 'myImage.jpeg')
    }
};
export const JPG: Story = {
    args: {
        file: new File(['file'], 'myImage.jpg')
    }
};
export const PNG: Story = {
    args: {
        file: new File(['file'], 'photo.png')
    }
};
export const JIFF: Story = {
    args: {
        file: new File(['file'], 'web-image.gif')
    }
};
