# DataGrid API (Refactor)

This folder provides the `DataGrid` entry point:

- `DataGrid` (named and default export): simplified client API using grouped option objects for readability, configurability, and type safety.

##  `DataGrid` API

```tsx
import { DataGrid } from '@/components/DataGrid';

<DataGrid
  items={items}
  columns={columns}
  columnSizingOptions={sizing}
  layout={{ title: 'My Grid', autoResize: true }}
  csv={{ headers, fileName: 'export', getItemArray, onDownload, isDownloading }}
  filter={{ defaultSearchTerm: 'alpha', useLargeSearchBox: false, onAdvanceSearch }}
  toolbar={{ action: <Actions/>, secondaryAction: <Secondary/> }}
  pagination={{ pagination, onPageChange }}
  selection={{ selectionMode: 'multiselect', selections, onSelect }}
  view={{ card: CardTemplate, cardViewOnly: false, gridView, setGridView }}
  loading={{ isLoading, loaderHeight: 240, loaderRows: 10 }}
  columnsConfig={{ hideIds: ['internalId'] }}
/>;
```


### Column IDs for ColumnSelector
- `columnsConfig.hideIds` and `columnsConfig.disableIds` accept display IDs (capitalized) that match column headers returned by `getColumnListArray`. For a column with `columnId: 'city'`, use `'City'`.
- The grid maps these display IDs back to the original `columnId` internally.

## Testing

- Unit tests added for `getFilteredList` and `useGridView`.
- Components `GridFilter` and `GridToolbar` are memoized and suitable for RTL/Storybook interaction tests.

## Common Patterns

Basic list:

```tsx
<DataGrid items={items} columns={columns} />
```

Toolbar action and loading state:

```tsx
<DataGrid
  items={items}
  columns={columns}
  toolbar={{ action: <NewButton to="/new" /> }}
  loading={{ isLoading: store.loading }}
/>
```

CSV export (array-only):

```tsx
<DataGrid
  items={items}
  columns={columns}
  csv={{ getItemArray }}
/>
```

Selection (multiselect):

```tsx
<DataGrid
  items={items}
  columns={columns}
  selection={{ selectionMode: 'multiselect', selections, onSelect }}
/>
```

Layout with auto-resize:

```tsx
<DataGrid
  items={items}
  columns={columns}
  layout={{ autoResize: true, className: styles.container }}
/>
```