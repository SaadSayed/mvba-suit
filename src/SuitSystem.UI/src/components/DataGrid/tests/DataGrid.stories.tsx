import type { Meta, StoryObj } from '@storybook/react-vite';
import React, { useState } from 'react';
import { within, userEvent, expect } from 'storybook/test';
import { DataGrid } from '..';
import { createTableColumn, TableColumnDefinition } from '@fluentui/react-components';

type Item = { id: string; name: string; city: string };

const columns: TableColumnDefinition<Item>[] = [
  createTableColumn<Item>({ columnId: 'name', renderHeaderCell: () => 'Name', renderCell: (i) => i.name }),
  createTableColumn<Item>({ columnId: 'city', renderHeaderCell: () => 'City', renderCell: (i) => i.city }),
];

const items: Item[] = [
  { id: '1', name: 'Alpha', city: 'Austin' },
  { id: '2', name: 'Bravo', city: 'Boston' },
  { id: '3', name: 'Charlie', city: 'Chicago' },
];

const meta: Meta<typeof DataGrid<Item>> = {
  title: 'Components/DataGrid/DataGrid',
  component: DataGrid<Item>,
};
export default meta;
type Story = StoryObj<typeof DataGrid<Item>>;

export const Basic_Filter_Filters_Rows: Story = {
  render: () => {
    const Wrapper = () => {
      const [term, setTerm] = useState('');
      return (
        <DataGrid<Item>
          items={items}
          columns={columns}
          columnSizingOptions={{}}
          filter={{}}
          toolbar={{}}
          view={{}}
          selection={{}}
          csv={{}}
          loading={{}}
        />
      );
    };
    return <Wrapper />;
  },
  play: async ({ canvasElement }) => {
    const c = within(canvasElement);
    const input = await c.findByRole('textbox', { name: /search/i });
    await userEvent.clear(input);
    await userEvent.type(input, 'Alpha');
    await expect(await c.findByText('Alpha')).toBeInTheDocument();
    // Non-matching row should not be found after filtering
    await expect(c.queryByText('Charlie')).toBeNull();
  },
};

export const View_Toggle_Shows_Card_View: Story = {
  render: () => {
    const Card = (item: Item) => (
      <div data-testid={`card-${item.id}`} style={{ border: '1px solid #ddd', padding: 8 }}>{item.name}</div>
    );
    return (
      <DataGrid<Item>
        items={items}
        columns={columns}
        columnSizingOptions={{}}
        view={{ card: Card }}
        toolbar={{}}
        filter={{}}
        selection={{}}
        csv={{}}
        loading={{}}
      />
    );
  },
  play: async ({ canvasElement }) => {
    const c = within(canvasElement);
    const toCard = await c.findByTestId('card-view-button');
    await userEvent.click(toCard);
    await expect(await c.findByTestId('card-1')).toBeInTheDocument();
    const toTable = await c.findByTestId('table-view-button');
    await userEvent.click(toTable);
    await expect(await c.findByText('Alpha')).toBeInTheDocument();
  },
};

let lastDownloadIds: string[] | null = null;
export const CSV_OnDownload_Receives_Selections: Story = {
  render: () => {
    lastDownloadIds = null;
    return (
      <DataGrid<Item>
        items={items}
        columns={columns}
        columnSizingOptions={{}}
        toolbar={{}}
        filter={{}}
        view={{}}
        selection={{ selections: ['2'] }}
        csv={{ onDownload: (ids) => { lastDownloadIds = ids; } }}
        loading={{}}
      />
    );
  },
  play: async ({ canvasElement }) => {
    const c = within(canvasElement);
    const btn = await c.findByTestId('csv-download-button');
    await userEvent.click(btn);
    expect(lastDownloadIds).toEqual(['2']);
  },
};

export const CSV_Shows_Spinner_When_Downloading: Story = {
  render: () => (
    <DataGrid<Item>
      items={items}
      columns={columns}
      columnSizingOptions={{}}
      toolbar={{}}
      filter={{}}
      view={{}}
      selection={{ selections: ['1'] }}
      csv={{ onDownload: () => {}, isDownloading: true }}
      loading={{}}
    />
  ),
  play: async ({ canvasElement }) => {
    const c = within(canvasElement);
    const spinner = await c.findByRole('progressbar');
    await expect(spinner).toBeInTheDocument();
  },
};

export const ColumnSelector_Toggles_Columns: Story = {
  render: () => (
    <DataGrid<Item>
      items={items}
      columns={columns}
      columnSizingOptions={{}}
      // Note: ColumnSelector keys are capitalized by getColumnListArray
      columnsConfig={{ disableIds: ['Name'], hideIds: ['City'] }}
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
    // Open column selector via tooltip label
    const openBtn = await c.findByRole('button', { name: /choose columns/i });
    await userEvent.click(openBtn);
    // Drawer renders in a portal; query from document body
    const body = within(canvasElement.ownerDocument.body);
    // Enable 'City' column and apply
    const cityCheckbox = await body.findByRole('checkbox', { name: /city/i });
    await userEvent.click(cityCheckbox);
    const applyBtn = await body.findByRole('button', { name: /apply/i });
    await userEvent.click(applyBtn);
    // City header should now be visible and Name should remain
    await expect(await c.findByText('City')).toBeInTheDocument();
    await expect(await c.findByText('Name')).toBeInTheDocument();
  },
};

// Validate ColumnSelector when original column IDs are PascalCase (e.g., 'Name', 'City')
export const ColumnSelector_Toggles_PascalCase_Columns: Story = {
  render: () => {
    const pascalColumns: TableColumnDefinition<Item>[] = [
      createTableColumn<Item>({ columnId: 'Name', renderHeaderCell: () => 'Name', renderCell: (i) => i.name }),
      createTableColumn<Item>({ columnId: 'City', renderHeaderCell: () => 'City', renderCell: (i) => i.city }),
    ];
    return (
      <DataGrid<Item>
        items={items}
        columns={pascalColumns}
        columnSizingOptions={{}}
        columnsConfig={{ disableIds: ['Name'], hideIds: ['City'] }}
        toolbar={{}}
        filter={{}}
        view={{}}
        selection={{}}
        csv={{}}
        loading={{}}
      />
    );
  },
  play: async ({ canvasElement }) => {
    const c = within(canvasElement);
    const openBtn = await c.findByRole('button', { name: /choose columns/i });
    await userEvent.click(openBtn);
    const body = within(canvasElement.ownerDocument.body);
    const cityCheckbox = await body.findByRole('checkbox', { name: /city/i });
    await userEvent.click(cityCheckbox);
    const applyBtn = await body.findByRole('button', { name: /apply/i });
    await userEvent.click(applyBtn);
    await expect(await c.findByText('City')).toBeInTheDocument();
    await expect(await c.findByText('Name')).toBeInTheDocument();
  },
};

// Mirrors Bankruptcy Tract List configuration with PascalCase IDs and multiple hidden columns
export const ColumnSelector_Toggles_TractList_Config: Story = {
  render: () => {
    type TractItem = {
      id: string;
      tractNumber: string;
      jurisdiction: string;
      accountNumber: string;
      status: string;
      assessedName: string;
      propertyDescription: string;
      situs: string;
      baseTax: string;
      totalDue: string;
      lastClaim: string;
    };

    const tractColumns: TableColumnDefinition<TractItem>[] = [
      createTableColumn<TractItem>({ columnId: 'TractNumber', renderHeaderCell: () => 'Tract #', renderCell: (i) => i.tractNumber }),
      createTableColumn<TractItem>({ columnId: 'Jurisdiction', renderHeaderCell: () => 'Jurisdiction', renderCell: (i) => i.jurisdiction }),
      createTableColumn<TractItem>({ columnId: 'AccountNumber', renderHeaderCell: () => 'Account Number', renderCell: (i) => i.accountNumber }),
      createTableColumn<TractItem>({ columnId: 'Status', renderHeaderCell: () => 'Status', renderCell: (i) => i.status }),
      createTableColumn<TractItem>({ columnId: 'AssessedName', renderHeaderCell: () => 'Assessed Name', renderCell: (i) => i.assessedName }),
      createTableColumn<TractItem>({ columnId: 'PropertyDescription', renderHeaderCell: () => 'Property Description', renderCell: (i) => i.propertyDescription }),
      createTableColumn<TractItem>({ columnId: 'Situs', renderHeaderCell: () => 'Situs', renderCell: (i) => i.situs }),
      createTableColumn<TractItem>({ columnId: 'BaseTax', renderHeaderCell: () => 'Base Tax', renderCell: (i) => i.baseTax }),
      createTableColumn<TractItem>({ columnId: 'TotalDue', renderHeaderCell: () => 'Total Due', renderCell: (i) => i.totalDue }),
      createTableColumn<TractItem>({ columnId: 'LastClaim', renderHeaderCell: () => 'Last Claim', renderCell: (i) => i.lastClaim }),
    ];

    const tractItems: TractItem[] = [
      {
        id: 't1',
        tractNumber: '1',
        jurisdiction: 'County A',
        accountNumber: 'ACC-001',
        status: 'Active',
        assessedName: 'John Doe',
        propertyDescription: 'Lot 1',
        situs: '123 Main St',
        baseTax: '$100.00',
        totalDue: '$120.00',
        lastClaim: '2024-01-01',
      },
    ];

    return (
      <DataGrid<TractItem>
        items={tractItems}
        columns={tractColumns}
        columnSizingOptions={{}}
        columnsConfig={{ disableIds: ['AccountNumber'], hideIds: ['Status', 'BaseTax', 'TotalDue', 'LastClaim'] }}
        toolbar={{}}
        filter={{}}
        view={{}}
        selection={{}}
        csv={{}}
        loading={{}}
      />
    );
  },
  play: async ({ canvasElement }) => {
    const c = within(canvasElement);
    const openBtn = await c.findByRole('button', { name: /choose columns/i });
    await userEvent.click(openBtn);
    const body = within(canvasElement.ownerDocument.body);
    // Enable 'Status' column and apply
    const statusCheckbox = await body.findByRole('checkbox', { name: /status/i });
    await userEvent.click(statusCheckbox);
    const applyBtn = await body.findByRole('button', { name: /apply/i });
    await userEvent.click(applyBtn);
    // Status header should now be visible; Tract # should remain
    await expect(await c.findByText('Status')).toBeInTheDocument();
    await expect(await c.findByText('Tract #')).toBeInTheDocument();
  },
};

export const ColumnSelector_Disabled_Checkbox_Is_Disabled: Story = {
  render: () => (
    <DataGrid<Item>
      items={items}
      columns={columns}
      columnSizingOptions={{}}
      // 'Name' checkbox should be disabled in the selector
      columnsConfig={{ disableIds: ['Name'], hideIds: [] }}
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
    const openBtn = await c.findByRole('button', { name: /choose columns/i });
    await userEvent.click(openBtn);
    const body = within(canvasElement.ownerDocument.body);
    const nameCheckbox = await body.findByRole('checkbox', { name: /name/i });
    await expect(nameCheckbox).toBeDisabled();
  },
};

export const Pagination_Changes_Page: Story = {
  render: () => {
    const Wrapper = () => {
      const [page, setPage] = React.useState(1);
      return (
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
          pagination={{
            pagination: {
              currentPage: page,
              totalPages: 5,
              itemsPerPage: 1,
              totalItems: 5,
            },
            onPageChange: (p) => setPage(p),
          }}
        />
      );
    };
    return <Wrapper />;
  },
  play: async ({ canvasElement }) => {
    const c = within(canvasElement);
    const back = await c.findByTestId('back');
    await expect(back).toBeDisabled();
    const next = await c.findByTestId('next');
    await userEvent.click(next);
    // Back should now be enabled on page 2
    await expect(back).not.toBeDisabled();
  },
};
