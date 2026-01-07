import {
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition,
    createTableColumn
} from '@fluentui/react-components';
import { useStore } from '../../../../../app/stores/store';
import { IHoldListItem } from '../../../../../app/interfaces/IHold';
import { DataGrid } from '../../../../../components/DataGrid';
import { getHoldsItemArr } from './utils';
import DataGridLink from '../../../../../components/DataGrid/Components/DataGridLink';
import { HoldsRoutePath } from '../routes';
import { observer } from 'mobx-react-lite';
import { PrioritySort } from '../../../../../components/ContextMenu/PrioritySort';
import React from 'react';
import ControlledContextButton from '../../../../../components/ContextMenu/ControlledContextButton';
import { useSuitReferenceStore } from '../../../../../app/stores/suitReferenceStore/store';
import NewLinkButton from '../../../../../components/buttons/NewLinkButton';
import { calculateColumnSizes, createSizingConfig, ColumnSizingConfig } from '../../../../../components/DataGrid/ColumnSizing/columnSizing';

const List = () => {
    const { holdsStore } = useSuitReferenceStore();
    const { layoutStore } = useStore();
    const holdsList = holdsStore.holdsList;

    const columns: TableColumnDefinition<IHoldListItem>[] = [
        createTableColumn<IHoldListItem>({
            columnId: 'name',
            compare: (a, b) => {
                return a.name.localeCompare(b.name);
            },
            renderHeaderCell: () => {
                return 'Name';
            },
            renderCell: (hold) => {
                const [open, setOpen] = React.useState(false);
                return (
                    <>
                        <TableCellLayout>
                            <DataGridLink
                                to={`${HoldsRoutePath.Holds}/${hold.id}`}
                            >
                                {hold.name}
                            </DataGridLink>
                            <TableCellActions>
                                <ControlledContextButton
                                    open={open}
                                    setOpen={setOpen}
                                    menuList={
                                        <>
                                            <PrioritySort
                                                sortNumber={hold.priority}
                                                setOpen={setOpen}
                                                setSortOrder={
                                                    holdsStore.setSortOrder
                                                }
                                            />
                                        </>
                                    }
                                />
                            </TableCellActions>
                        </TableCellLayout>
                    </>
                );
            }
        }),
        createTableColumn<IHoldListItem>({
            columnId: 'prioritySort',
            compare: (a, b) => {
                return a.priority - b.priority;
            },
            renderHeaderCell: () => {
                return 'Priority';
            },
            renderCell: (hold) => {
                return hold.priority;
            }
        })
    ];

    const sizingConfig: ColumnSizingConfig<string> = createSizingConfig({
        fixedWidths: {
            name: 300,
            prioritySort: 100,
        }
    });

    const columnSizingOptions = calculateColumnSizes(
        layoutStore.gridDimensions.width,
        columns,
        sizingConfig
    );

    return (
        <>
            <DataGrid<IHoldListItem>
                items={holdsList}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                csv={{ getItemArray: getHoldsItemArr }}
                toolbar={{ action: <NewLinkButton to={HoldsRoutePath.NewHold} tooltip="Create New" /> }}
                loading={{ isLoading: holdsStore.loading }}
            />
        </>
    );
};
export default observer(List);
