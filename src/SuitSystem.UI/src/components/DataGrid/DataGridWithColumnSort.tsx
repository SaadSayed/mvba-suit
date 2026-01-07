import {
    DataGridBody,
    DataGridRow,
    DataGrid,
    DataGridHeader,
    DataGridCell,
    DataGridProps,
    DataGridHeaderCell,
    TableRowId
} from '@fluentui/react-components';

import {
    DndContext,
    closestCenter,
    KeyboardSensor,
    PointerSensor,
    useSensor,
    useSensors,
    DragEndEvent,
    DragStartEvent,
    DragOverEvent
} from '@dnd-kit/core';
import { restrictToHorizontalAxis } from '@dnd-kit/modifiers';
import {
    arrayMove,
    SortableContext,
    horizontalListSortingStrategy
} from '@dnd-kit/sortable';

import { DefaultGridProps } from './types';
// For column sizing helpers and guidance, see components/DataGrid/README.md
import { useStore } from '../../app/stores/store';
import { observer } from 'mobx-react-lite';
import { TableLoader } from '../Loaders/pageTypes/Table';
import { useEffect, useMemo, useRef, useState } from 'react';
import SortableHeaderCell from './SortableHeaderCell';
import { getRowId } from './utilities/getRowId';
import { useDraggeableStyles, useGridRowStyles } from './styles';
import DragColumn from './DragColumn';

const DefaultGrid = <Type extends { id: string }>(props: DefaultGridProps<Type>) => {
    const { layoutStore } = useStore();
    
    // Keep original arrays stable
    const prevColsRef = useRef(props.columns);
    const prevItemsRef = useRef(props.items);

    const [items, setItems] = useState(props.items);
    const [columns, setColumns] = useState(props.columns || []);
    const [activeColId, setActiveColId] = useState<string | null>(null);
    const [overlayWidth, setOverlayWidth] = useState<number | null>(null);
    const [dropX, setDropX] = useState<number | null>(null);

    // Persist sizing options (do NOT recreate on every prop/selections change)
    const [columnSizingOptions, setColumnSizingOptions] = useState(
        () => props.columnSizingOptions || {}
    );

    const headerRef = useRef<HTMLDivElement | null>(null);

    // Only update columns/items if reference truly changed (not when only selections change)
    // This avoids resetting internal DataGrid state like column widths on every selection change.
    useEffect(() => {
        if (prevColsRef.current !== props.columns) {
            prevColsRef.current = props.columns;
            setColumns(props.columns);
        }
        if (prevItemsRef.current !== props.items) {
            prevItemsRef.current = props.items;
            setItems(props.items);
        }
    }, [props.columns, props.items]);

    // Memoize selected items reference so DataGrid sees same object if content equal
    const selectedItemsMemo = useMemo(
        () => props.selections,
        [props.selections]
    ); // If parent recreates array unnecessarily, memoize there instead.

    // keep your sensors (with distance to preserve click/resize)
    const sensors = useSensors(
        useSensor(PointerSensor, { activationConstraint: { distance: 6 } }),
        useSensor(KeyboardSensor)
    );

    const columnIds = useMemo(() => columns.map((c) => c.columnId), [columns]);

    const getHeaderCellEl = (colId: string) =>
        headerRef.current?.querySelector(
            `[data-col-id="${colId}"]`
        ) as HTMLElement | null;

    const handleDragStart = (e: DragStartEvent) => {
        const id = String(e.active.id);
        setActiveColId(id);
        const el = getHeaderCellEl(id);
        if (el) setOverlayWidth(el.getBoundingClientRect().width);
    };

    const handleDragOver = (e: DragOverEvent) => {
        const overId = e.over?.id ? String(e.over.id) : null;
        if (!overId) {
            setDropX(null);
            return;
        }
        const overEl = getHeaderCellEl(overId);
        const containerRect = headerRef.current?.getBoundingClientRect();
        if (!overEl || !containerRect) return;

        const overRect = overEl.getBoundingClientRect();
        const from = columns.findIndex((c) => c.columnId === activeColId);
        const to = columns.findIndex((c) => c.columnId === overId);
        if (from < 0 || to < 0) return;

        // If dragging from left to right, show line on the right side of the "over" column, else on the left
        const insertAfter = from < to;
        const x = insertAfter ? overRect.right : overRect.left;
        setDropX(x - containerRect.left); // position relative to header container
    };

    const handleDragEnd = (e: DragEndEvent) => {
        const { active, over } = e;
        setActiveColId(null);
        setOverlayWidth(null);
        setDropX(null);
        if (!over || active.id === over.id) return;

        setColumns((prev) => {
            const from = prev.findIndex((c) => c.columnId === active.id);
            const to = prev.findIndex((c) => c.columnId === over.id);
            return from < 0 || to < 0 ? prev : arrayMove(prev, from, to);
        });
    };

    const handleKeyboardMove = (colId: string, dir: 'left' | 'right') => {
        if (colId === 'selection' || colId === 'actions') return;
        setColumns((prev) => {
            const from = prev.findIndex((c) => c.columnId === colId);
            if (from < 0) return prev;
            const to = dir === 'right' ? Math.min(prev.length - 1, from + 1) : Math.max(0, from - 1);
            if (to === from) return prev;
            return arrayMove(prev, from, to);
        });
    };

    const onSelectionChange: DataGridProps['onSelectionChange'] = (
        _e,
        data
    ) => {
        props.onSelect?.(Array.from(data.selectedItems));
    };

    const styles = useGridRowStyles();
    const draggableStyles = useDraggeableStyles();

    return (
        <>
            <div
                style={{
                    width: layoutStore.gridDimensions.width
                }}
                className={props.autoResize ? '' : undefined}
            >
                <DndContext
                    sensors={sensors}
                    collisionDetection={closestCenter}
                    modifiers={[restrictToHorizontalAxis]}
                    onDragStart={handleDragStart}
                    onDragOver={handleDragOver}
                    onDragEnd={handleDragEnd}
                >
                    <SortableContext
                        items={columnIds}
                        strategy={horizontalListSortingStrategy}
                    >
                        <DataGrid
                            size={layoutStore.screenSize}
                            items={items}
                            columns={columns}
                            selectedItems={selectedItemsMemo}
                            sortable
                            resizableColumns
                            getRowId={getRowId}
                            focusMode="composite"
                            columnSizingOptions={columnSizingOptions}
                            selectionMode={props.selectionMode}
                            onSelectionChange={onSelectionChange}
                        >
                            <DataGridHeader className={styles.header}>
                                {/* ref on a wrapper that bounds all header cells (position relative for indicator) */}
                                <div
                                    ref={headerRef}
                                    style={{ position: 'relative' }}
                                >
                                    {/* drop indicator line */}
                                    {dropX != null && (
                                        <div
                                            className={
                                                draggableStyles.dropIndicator
                                            }
                                            style={{
                                                left: dropX - 1 // center 2px line
                                            }}
                                        />
                                    )}
                                    <DataGridRow appearance="none">
                                        {({ renderHeaderCell, columnId }) => (
                                            <DataGridHeaderCell
                                                data-col-id={String(columnId)}
                                            >
                                                <SortableHeaderCell
                                                    columnId={String(columnId)}
                                                    disableDrag={
                                                        columnId ===
                                                            'selection' ||
                                                        columnId === 'actions'
                                                    }
                                                    active={
                                                        activeColId ===
                                                        String(columnId)
                                                    }
                                                    onKeyboardMove={(dir) =>
                                                        handleKeyboardMove(String(columnId), dir)
                                                    }
                                                >
                                                    {renderHeaderCell()}
                                                </SortableHeaderCell>
                                            </DataGridHeaderCell>
                                        )}
                                    </DataGridRow>
                                </div>
                            </DataGridHeader>
                            {props.isLoading ? (
                                <TableLoader
                                    height={props.loaderHeight}
                                    rows={props.loaderRows}
                                />
                            ) : (
                                <DataGridBody<Type>>
                                    {({ item, rowId }) => (
                                        <DataGridRow<Type>
                                            key={rowId}
                                            className={
                                                props?.selections?.includes(
                                                    rowId
                                                )
                                                    ? undefined
                                                    : styles.rows
                                            }
                                        >
                                            {({ renderCell }) => (
                                                <DataGridCell>
                                                    {renderCell(item)}
                                                </DataGridCell>
                                            )}
                                        </DataGridRow>
                                    )}
                                </DataGridBody>
                            )}
                        </DataGrid>
                    </SortableContext>

                    <DragColumn
                        overlayWidth={overlayWidth || undefined}
                        columns={columns}
                        activeColId={activeColId}
                    />
                </DndContext>
            </div>
            <div
                style={{
                    minHeight: props.autoResize
                        ? 0
                        : layoutStore.gridDimensions.height * 0.8
                }}
            />
        </>
    );
};
export default observer(DefaultGrid);
