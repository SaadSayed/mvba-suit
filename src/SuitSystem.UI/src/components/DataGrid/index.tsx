import { ICustomColumnConfig } from './types';
import React, { useEffect, useMemo, useState } from 'react';
import DefaultGrid from './DefaultGrid';
import { getColumnListArray } from './utilities/getColumnListArray';
import ColumnSelector from './ColumnSelector';
import { DataGridProps } from './types';
import { createTableColumn, TableColumnDefinition } from '@fluentui/react-components';

const customColumn = (
    columnIds: string[],
    defaultColumnIds: string[],
    handleColumnChange: (values: Record<string, boolean>) => void,
    columnConfig: ICustomColumnConfig
) =>
    createTableColumn({
        columnId: 'actions',
        renderHeaderCell: () => {
            return (
                <>
                    <ColumnSelector
                        handleColumnChange={handleColumnChange}
                        columnIds={columnIds}
                        defaultColumnIds={defaultColumnIds}
                        columnConfig={columnConfig}
                    />
                </>
            );
        },
        renderCell: () => <div></div>
    });


export const DataGrid = <T extends { id: string }>(props: DataGridProps<T>) => {
    const displayIds = useMemo(() => getColumnListArray(props.columns), [props.columns]);

    // Case-insensitive mapping from any provided id to the original column id
    const toOriginalId = React.useCallback(
        (id: string): string => {
            const target = id.toLowerCase();
            const found = props.columns.find(
                (col) => String(col.columnId).toLowerCase() === target
            );
            return found ? String(found.columnId) : id;
        },
        [props.columns]
    );

    const hideDisplayIds = props.columnsConfig?.hideIds || [];
    const hideOriginalIds = useMemo(
        () => hideDisplayIds.map((d) => toOriginalId(d)),
        [hideDisplayIds, toOriginalId]
    );

    const [columnIds, setColumnIds] = React.useState<string[]>(
        displayIds.filter((id) => !hideDisplayIds.includes(id))
    );
    const [columns, setColumns] = useState<TableColumnDefinition<T>[]>(
        props.columns.filter((col) => !hideOriginalIds.includes(String(col.columnId)))
    );

    const handleColumnChange = (values: Record<string, boolean>) => {
        // values keys are display IDs
        const selectedDisplay = displayIds.filter((id) => values[id]);
        setColumnIds(selectedDisplay);
        const selectedOriginal = new Set(
            selectedDisplay.map((d) => toOriginalId(d))
        );

        const updatedColumns = props.columns.filter((col) =>
            selectedOriginal.has(String(col.columnId))
        );
        if (
            !updatedColumns.some((col) => col.columnId === 'actions') &&
            props.columnsConfig
        ) {
            updatedColumns.push(
                customColumn(selectedDisplay, displayIds, handleColumnChange, props.columnsConfig)
            );
        }
        setColumns(updatedColumns);
    };

    useEffect(() => {
        if (
            !columns.some((col) => col.columnId === 'actions') &&
            props.columnsConfig
        ) {
            setColumns([
                ...columns,
                customColumn(columnIds, displayIds, handleColumnChange, props.columnsConfig)
            ]);
        }
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []);

    return (
        <DefaultGrid<T>
            items={props.items}
            columns={columns}
            columnSizingOptions={props.columnSizingOptions}
            // Layout
            className={props.layout?.className}
            title={props.layout?.title}
            autoResize={props.layout?.autoResize}
            // CSV
            csvHeaders={props.csv?.headers}
            fileName={props.csv?.fileName}
            getItemArray={props.csv?.getItemArray}
            onCSVDownload={props.csv?.onDownload}
            isCSVDownloading={props.csv?.isDownloading}
            // Toolbar
            action={props.toolbar?.action}
            secondaryAction={props.toolbar?.secondaryAction}
            hideToolbar={props.toolbar?.hideToolbar}
            // Filter
            onAdvanceSearch={props.filter?.onAdvanceSearch}
            defaultSearchTerm={props.filter?.defaultSearchTerm}
            useLargeSearchBox={props.filter?.useLargeSearchBox}
            hideFilter={props.filter?.hideFilter}
            // Pagination
            onPageChange={props.pagination?.onPageChange}
            pagination={props.pagination?.pagination}
            // View / Card
            card={props.view?.card}
            cardViewOnly={props.view?.cardViewOnly}
            gridView={props.view?.gridView}
            setGridView={props.view?.setGridView}
            // Selection
            selectionMode={props.selection?.selectionMode}
            onSelect={props.selection?.onSelect}
            selections={props.selection?.selections}
            // Loading
            isLoading={props.loading?.isLoading}
            loaderHeight={props.loading?.loaderHeight}
            loaderRows={props.loading?.loaderRows}
        />
    );
};

export default DataGrid;
