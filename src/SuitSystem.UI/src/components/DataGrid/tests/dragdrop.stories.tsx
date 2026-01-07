import type { Meta, StoryObj } from '@storybook/react-vite';
import React from 'react';
import { within, userEvent, expect } from 'storybook/test';
import { DataGrid } from '..';
import { createTableColumn, TableColumnDefinition } from '@fluentui/react-components';

type Item = { id: string; name: string; city: string; state: string };

const columns: TableColumnDefinition<Item>[] = [
  createTableColumn<Item>({ columnId: 'name', renderHeaderCell: () => 'Name', renderCell: (i) => i.name }),
  createTableColumn<Item>({ columnId: 'city', renderHeaderCell: () => 'City', renderCell: (i) => i.city }),
  createTableColumn<Item>({ columnId: 'state', renderHeaderCell: () => 'State', renderCell: (i) => i.state }),
];

const items: Item[] = [
  { id: '1', name: 'Alpha', city: 'Austin', state: 'TX' },
  { id: '2', name: 'Bravo', city: 'Boston', state: 'MA' },
];

const meta: Meta<typeof DataGrid<Item>> = {
  title: 'Components/DataGrid/DragDrop',
  component: DataGrid<Item>,
};
export default meta;
type Story = StoryObj<typeof DataGrid<Item>>;

export const Keyboard_Reorder_Moves_Header_Right: Story = {
  render: () => (
    <DataGrid<Item>
      items={items}
      columns={columns}
      columnSizingOptions={{}}
      toolbar={{}}
      filter={{}}
      view={{}}
      selection={{}}
      csv={{}}
      loading={{}}
    />
  ),
  play: async ({ canvasElement }) => {
    const c = within(canvasElement);
    const nameHandle = await c.findByLabelText(/reorder name/i);
    nameHandle.focus();
    await userEvent.keyboard('{Space}');
    await userEvent.keyboard('{ArrowRight}{ArrowRight}{ArrowRight}{ArrowRight}');
    await userEvent.keyboard('{Space}');

    const headers = await c.findAllByRole('columnheader');
    const headerTexts = headers.map((h) => h.textContent?.trim()).filter(Boolean);
    await expect(headerTexts).toEqual(['City', 'Name', 'State']);
  },
};
