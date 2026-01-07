import type { Meta, StoryObj } from '@storybook/react-vite';
import React from 'react';
import { createTableColumn, TableColumnDefinition } from '@fluentui/react-components';
import { within, userEvent, expect } from 'storybook/test';
import GridToolbar from '../index';

type Item = { id: string; name: string };

const columns: TableColumnDefinition<Item>[] = [
  createTableColumn<Item>({ columnId: 'name', renderHeaderCell: () => 'Name', renderCell: (i) => i.name }),
];

const Template = (args: any) => <GridToolbar<Item> {...args} />;

const meta: Meta<typeof Template> = {
  title: 'Components/DataGrid/GridToolbar',
  component: Template,
};

export default meta;
type Story = StoryObj<typeof Template>;

let lastDownloadIds: string[] | null = null;
export const CSV_Download_Click_Calls_OnDownload: Story = {
  args: {
    action: <></>,
    secondaryAction: <></>,
    isLoading: false,
    items: [{ id: '1', name: 'Alpha' }, { id: '2', name: 'Beta' }],
    columns,
    selections: ['2'],
    onCSVDownload: (ids: string[]) => { lastDownloadIds = ids; },
  },
  play: async ({ canvasElement }) => {
    // reset capture
    lastDownloadIds = null;
    const canvas = within(canvasElement);
    const btn = await canvas.findByTestId('csv-download-button');
    await userEvent.click(btn);
    expect(lastDownloadIds).toEqual(["2"]);
  },
};

export const CSV_Shows_Spinner_When_Downloading: Story = {
  args: {
    items: [{ id: '1', name: 'Alpha' }],
    columns,
    isCSVDownloading: true,
    onCSVDownload: () => {},
  },
  play: async ({ canvasElement }) => {
    const canvas = within(canvasElement);
    // Spinner should be present
    const spinner = await canvas.findByRole('progressbar');
    expect(spinner).toBeInTheDocument();
  },
};
