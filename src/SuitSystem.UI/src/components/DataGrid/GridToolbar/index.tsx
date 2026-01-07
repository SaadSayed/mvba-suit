import React from 'react';
import { Toolbar, ToolbarDivider, ToolbarButton, SkeletonItem } from '@fluentui/react-components';
import CSVDownloadButton from '../../buttons/CSVDownloadButton';
import GridViewSelector from '../GridViewSelector';
import { TableColumnDefinition, TableRowId } from '@fluentui/react-components';

interface GridToolbarProps<T extends { id: string }> {
  action?: React.ReactNode;
  secondaryAction?: React.ReactNode;
  isLoading?: boolean;
  items: T[];
  columns: TableColumnDefinition<T>[];
  csvHeaders?: string[];
  fileName?: string;
  getItemArray?: (item: T) => string[];
  selections?: TableRowId[];
  onCSVDownload?: (ids: string[]) => void;
  isCSVDownloading?: boolean;
  showGridViewSelector?: boolean;
  uniqueGridView?: 'tableView' | 'cardView';
  setGridView?: (view: 'tableView' | 'cardView') => void;
}

const GridToolbar = <T extends { id: string }>({
  action,
  secondaryAction,
  isLoading,
  items,
  columns,
  csvHeaders,
  fileName,
  getItemArray,
  selections,
  onCSVDownload,
  isCSVDownloading,
  showGridViewSelector,
  uniqueGridView,
  setGridView,
}: GridToolbarProps<T>) => {
  return (
    <Toolbar>
      {action ? <>{action}</> : <></>}
      {isLoading ? (
        <ToolbarButton icon={<SkeletonItem size={16} />} />
      ) : (
        <CSVDownloadButton<T>
          items={items}
          csvHeaders={csvHeaders}
          fileName={fileName}
          getItemArray={getItemArray}
          columns={columns}
          selections={selections}
          onDownload={onCSVDownload}
          isCSVDownloading={isCSVDownloading}
        />
      )}
      {showGridViewSelector && setGridView ? (
        <GridViewSelector uniqueGridView={uniqueGridView} setGridView={setGridView} />
      ) : (
        <></>
      )}
      {secondaryAction ? (
        <>
          {' '}
          <ToolbarDivider />
          {secondaryAction}
        </>
      ) : (
        <></>
      )}
    </Toolbar>
  );
};

GridToolbar.displayName = 'GridToolbar';
const MemoGridToolbar = React.memo(GridToolbar) as typeof GridToolbar;
export default MemoGridToolbar;
