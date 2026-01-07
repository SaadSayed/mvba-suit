import { TableColumnDefinition, TableColumnSizingOptions, TableRowId } from '@fluentui/react-components';
import { IPagination } from '../../app/stores/pagination';
import { IUserGridView } from '../../app/stores/interfaces';

// Column configuration for optional ColumnSelector support
export interface ICustomColumnConfig {
  disableIds: string[];
  hideIds?: string[];
}

export interface DataGridCsvOptions<T> {
  headers?: string[];
  fileName?: string;
  getItemArray?: (item: T) => string[];
  onDownload?: (ids: string[]) => void;
  isDownloading?: boolean;
}

export interface DataGridFilterOptions {
  defaultSearchTerm?: string;
  useLargeSearchBox?: boolean;
  onAdvanceSearch?: (searchTerm: string) => void;
  hideFilter?: boolean;
}

export interface DataGridToolbarOptions {
  action?: React.ReactNode;
  secondaryAction?: React.ReactNode;
  hideToolbar?: boolean;
}

export interface DataGridPaginationOptions {
  pagination: IPagination;
  onPageChange: (page: number) => void;
}

export interface DataGridSelectionOptions {
  selectionMode?: 'single' | 'multiselect';
  onSelect?: (tableIds: TableRowId[]) => void;
  selections?: TableRowId[];
}

export interface DataGridViewOptions<T> {
  card?: (
    item: T,
    onSelect: (id: string) => void,
    isSelected: boolean
  ) => JSX.Element;
  cardViewOnly?: boolean;
  gridView?: IUserGridView;
  setGridView?: (view: IUserGridView) => void;
}

export interface DataGridLoadingOptions {
  isLoading?: boolean;
  loaderHeight?: number;
  loaderRows?: number;
}

export interface DataGridLayoutOptions {
  className?: string;
  title?: string;
  autoResize?: boolean;
}

export interface DataGridProps<T extends { id: string }> {
  items: T[];
  columns: TableColumnDefinition<T>[];
  columnSizingOptions: TableColumnSizingOptions;

  csv?: DataGridCsvOptions<T>;
  filter?: DataGridFilterOptions;
  toolbar?: DataGridToolbarOptions;
  pagination?: DataGridPaginationOptions;
  selection?: DataGridSelectionOptions;
  view?: DataGridViewOptions<T>;
  loading?: DataGridLoadingOptions;
  layout?: DataGridLayoutOptions;
  columnsConfig?: ICustomColumnConfig;
}

// Internal flat props used by DefaultGrid (implementation detail)
export interface DefaultGridProps<T extends { id: string }> {
  // core
  className?: string;
  title?: string;
  items: T[];
  columns: TableColumnDefinition<T>[];
  columnSizingOptions: TableColumnSizingOptions;
  autoResize?: boolean;

  // selection
  selectionMode?: 'single' | 'multiselect';
  onSelect?: (tableIds: TableRowId[]) => void;
  selections?: TableRowId[];

  // loading
  isLoading?: boolean;
  loaderHeight?: number;
  loaderRows?: number;

  // toolbar
  action?: React.ReactNode;
  secondaryAction?: React.ReactNode;
  hideToolbar?: boolean;

  // filter
  onAdvanceSearch?: (searchTerm: string) => void;
  defaultSearchTerm?: string;
  useLargeSearchBox?: boolean;
  hideFilter?: boolean;

  // pagination
  onPageChange?: (page: number) => void;
  pagination?: IPagination;

  // card/view
  card?: (
    item: T,
    onSelect: (id: string) => void,
    isSelected: boolean
  ) => JSX.Element;
  cardViewOnly?: boolean;
  gridView?: IUserGridView;
  setGridView?: (view: IUserGridView) => void;

  // csv
  getItemArray?: (item: T) => string[];
  csvHeaders?: string[];
  fileName?: string;
  onCSVDownload?: (ids: string[]) => void;
  // preferred internal flag
  isCSVDownloading?: boolean;
}
