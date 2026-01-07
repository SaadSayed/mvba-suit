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

import { CommonListActionRow } from '../../../../components/FormPage/common/CommonListActionRow';
import DataGridLink from '../../../../components/DataGrid/Components/DataGridLink';
import ContextButton from '../../../../components/ContextMenu/ContextButton';
import { BankruptcyCourtPath } from '../routes';
import { useBankruptcyReferenceStore } from '../../../../app/stores/bankruptcyReferenceStore/store';
import { IBankruptcyCourt } from '../interfaces';
import ActionList from './View/ActionList';
import ViewCard from './View/CardView';
import { getItemArr } from './View/getItemArr';
import { useStore } from '../../../../app/stores/store';
import { calculateColumnSizes, presetCompact, ColumnSizingConfig } from '../../../../components/DataGrid/ColumnSizing/columnSizing';
import { bankruptcyChangeDataPermissions } from '../../../../components/layout/Menu/ReferenceMenu/permissions';

const List = () => {
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { bankruptcyCourtStore } = useBankruptcyReferenceStore();
    const courts: IBankruptcyCourt[] = bankruptcyCourtStore.courtList;
    const { userStore, layoutStore } = useStore();
    const { effectiveUserPermissions } = userStore;
     const BKReferencePermissions  = bankruptcyChangeDataPermissions(effectiveUserPermissions);

    const columns: TableColumnDefinition<IBankruptcyCourt>[] = [
        createTableColumn<IBankruptcyCourt>({
            columnId: 'state',
            compare: (a, b) => a.state.value.localeCompare(b.state.value),
            renderHeaderCell: () => 'State',
            renderCell: (court) => {
                return (
                    <TableCellLayout>
                        <DataGridLink
                            to={`${BankruptcyCourtPath.List}/${court.id}`}
                        >
                            {court.state.label}
                        </DataGridLink>
                        <TableCellActions>
                            <ContextButton
                                menuList={<ActionList court={court} />}
                            />
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyCourt>({
            columnId: 'district',
            compare: (a, b) => a.district.localeCompare(b.district),
            renderHeaderCell: () => 'District',
            renderCell: (court) => (
                <TableCellLayout truncate>{court.district}</TableCellLayout>
            )
        }),
        createTableColumn<IBankruptcyCourt>({
            columnId: 'division',
            renderHeaderCell: () => 'Divsion',
            renderCell: (court) => {
                return (
                    <TableCellLayout truncate>{court.division}</TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyCourt>({
            columnId: 'city',
            compare: (a, b) => a.city.localeCompare(b.city),
            renderHeaderCell: () => 'City',
            renderCell: (court) => (
                <TableCellLayout truncate>{court.city}</TableCellLayout>
            )
        })
    ];

    const sizingConfig: ColumnSizingConfig<string> = presetCompact({
        fixedWidths: {
            state: 150,
            district: 200,
            division: 300,
            city: 150,
        }
    });

    const columnSizingOptions = calculateColumnSizes(
        layoutStore.gridDimensions.width,
        columns,
        sizingConfig
    );

    const createCard = (
        court: IBankruptcyCourt,
        onSelect: (id: string) => void,
        isSelected: boolean
    ) => {
        return (
            <ViewCard
                court={court}
                onSelect={onSelect}
                isSelected={isSelected}
            />
        );
    };

    return (
        <>
            <DataGrid<IBankruptcyCourt>
                items={courts}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                view={{ card: createCard }}
                csv={{ getItemArray: getItemArr }}
                toolbar={{
                    action: (
                        <CommonListActionRow
                            selections={selections}
                            editPermissions={BKReferencePermissions}
                            onDelete={bankruptcyCourtStore.deleteCourt}
                            isDownloading={false}
                            name="attorneys"
                            includeNewButton
                        />
                    )
                }}
                selection={{ selectionMode: 'multiselect', onSelect: setSelections, selections }}
                loading={{ isLoading: bankruptcyCourtStore.loading }}
            />
        </>
    );
};
export default observer(List);
