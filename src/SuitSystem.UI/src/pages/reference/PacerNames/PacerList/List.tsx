import { observer } from 'mobx-react-lite';
import {
    createTableColumn,
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId
} from '@fluentui/react-components';
import { DataGrid } from '../../../../components/DataGrid';
import { useState } from 'react';
import { useStore } from '../../../../app/stores/store';
import { calculateColumnSizes, createSizingConfig, ColumnSizingConfig } from '../../../../components/DataGrid/ColumnSizing/columnSizing';
import { CommonListActionRow } from '../../../../components/FormPage/common/CommonListActionRow';
import DataGridLink from '../../../../components/DataGrid/Components/DataGridLink';
import ContextButton from '../../../../components/ContextMenu/ContextButton';
import { useBankruptcyReferenceStore } from '../../../../app/stores/bankruptcyReferenceStore/store';
import { IPacer } from '../interfaces';
import { PacerNamePath } from '../routes';
import ActionList from './View/ActionList';

const List = () => {
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { pacerNameStore } = useBankruptcyReferenceStore();
    const pacers: IPacer[] = pacerNameStore.pacerList;
    const { layoutStore } = useStore();

    const columns: TableColumnDefinition<IPacer>[] = [
        createTableColumn<IPacer>({
            columnId: 'PacerName',
            compare: (a, b) => a.pacerName.localeCompare(b.pacerName),
            renderHeaderCell: () => 'Pacer Name',
            renderCell: (pacer) => {
                return (
                    <TableCellLayout>
                        <DataGridLink to={`${PacerNamePath.List}/${pacer.id}`}>
                            {pacer.pacerName}
                        </DataGridLink>
                        <TableCellActions>
                            <ContextButton
                                menuList={<ActionList pacer={pacer} />}
                            />
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IPacer>({
            columnId: 'CorrectedName',
            compare: (a, b) => a.correctedName.localeCompare(b.correctedName),
            renderHeaderCell: () => 'Corrected Name',
            renderCell: (pacer) => (
                <TableCellLayout truncate>
                    {pacer.correctedName}
                </TableCellLayout>
            )
        }),


    ];

    const sizingConfig: ColumnSizingConfig<string> = createSizingConfig({
        fixedWidths: {
            PacerName: 250,
            CorrectedName: 250,
        }
    });

    const columnSizingOptions = calculateColumnSizes(
        layoutStore.gridDimensions.width,
        columns,
        sizingConfig
    );

    return (
        <>
            <DataGrid<IPacer>
                items={pacers}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                toolbar={{
                    action: (
                        <CommonListActionRow
                            selections={selections}
                            editPermissions={true}
                            onDelete={pacerNameStore.deletePacer}
                            name="pacer name"
                            includeNewButton
                        />
                    )
                }}
                selection={{ selectionMode: 'multiselect', onSelect: setSelections, selections }}
                loading={{ isLoading: pacerNameStore.loading }}
            />
        </>
    );
};
export default observer(List);
