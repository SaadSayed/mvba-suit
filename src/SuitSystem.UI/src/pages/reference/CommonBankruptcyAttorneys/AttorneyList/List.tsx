import { observer } from 'mobx-react-lite';
import { ICommonBankruptcyAttorney } from '../interface';
import {
    createTableColumn,
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId
} from '@fluentui/react-components';
import { DataGrid } from '../../../../components/DataGrid';
import { useState } from 'react';
import ViewCard from './View/CardView';
import { getItemArr } from './View/getItemArr';
import { CommonListActionRow } from '../../../../components/FormPage/common/CommonListActionRow';
import { formatAddressAsString } from '../../../../app/utilities/address/formatAddressAsString';
import DataGridLink from '../../../../components/DataGrid/Components/DataGridLink';
import ContextButton from '../../../../components/ContextMenu/ContextButton';
import { CommonBankruptcyAttorneyPath } from '../routes';
import ActionList from './View/ActionList';
import { useBankruptcyReferenceStore } from '../../../../app/stores/bankruptcyReferenceStore/store';
import { useStore } from '../../../../app/stores/store';
import { calculateColumnSizes, createSizingConfig, ColumnSizingConfig } from '../../../../components/DataGrid/ColumnSizing/columnSizing';
import { bankruptcyChangeDataPermissions } from '../../../../components/layout/Menu/ReferenceMenu/permissions';
import { IBankruptcyAttorney } from '../../../Bankruptcy/Attorney/interfaces';

const List = () => {
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { commonBankruptcyAttorneyStore } = useBankruptcyReferenceStore();
    const attorneys =
        commonBankruptcyAttorneyStore.attorneyList;

    const { userStore, layoutStore } = useStore();
    const { effectiveUserPermissions } = userStore;
     const BKReferencePermissions  = bankruptcyChangeDataPermissions(effectiveUserPermissions);

    const columns: TableColumnDefinition<ICommonBankruptcyAttorney>[] = [
        createTableColumn<ICommonBankruptcyAttorney>({
            columnId: 'Name',
            compare: (a, b) => a.name.localeCompare(b.name),
            renderHeaderCell: () => 'Name',
            renderCell: (attorney) => {
                return (
                    <TableCellLayout>
                        <DataGridLink
                            to={`${CommonBankruptcyAttorneyPath.List}/${attorney.id}`}
                        >
                            {attorney.name}
                        </DataGridLink>
                        <TableCellActions>
                            <ContextButton
                                menuList={<ActionList attorney={attorney} />}
                            />
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<ICommonBankruptcyAttorney>({
            columnId: 'FirmName',
            compare: (a, b) => a.firmName.localeCompare(b.firmName),
            renderHeaderCell: () => 'Firm Name',
            renderCell: (attorney) => (
                <TableCellLayout truncate>{attorney.firmName}</TableCellLayout>
            )
        }),
        createTableColumn<ICommonBankruptcyAttorney>({
            columnId: 'Address',
            renderHeaderCell: () => 'Address',
            renderCell: (attorney) => {
                return (
                    <TableCellLayout truncate>
                        {formatAddressAsString(attorney.address)}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<ICommonBankruptcyAttorney>({
            columnId: 'Email',
            compare: (a, b) => a.fax.number.localeCompare(b.email),
            renderHeaderCell: () => 'Email',
            renderCell: (attorney) => (
                <TableCellLayout truncate>{attorney.email}</TableCellLayout>
            )
        }),
        createTableColumn<ICommonBankruptcyAttorney>({
            columnId: 'Phone',
            compare: (a, b) => a.phone.number.localeCompare(b.phone.number),
            renderHeaderCell: () => 'Phone',
            renderCell: (attorney) => (
                <TableCellLayout truncate>
                    {attorney.phone.formattedNumber}
                </TableCellLayout>
            )
        }),
        createTableColumn<ICommonBankruptcyAttorney>({
            columnId: 'Fax',
            compare: (a, b) => a.fax.number.localeCompare(b.fax.number),
            renderHeaderCell: () => 'Fax',
            renderCell: (attorney) => (
                <TableCellLayout truncate>
                    {attorney.fax.formattedNumber}
                </TableCellLayout>
            )
        })
    ];
    const sizingConfig: ColumnSizingConfig<string> = createSizingConfig({
        fixedWidths: {
            Name: 200,
            FirmName: 200,
            Phone: 150,
            Fax: 150,
        },
        flexWeights: {
            Address: 0.75,
            Email: 0.25,
        },
    });

    const columnSizingOptions = calculateColumnSizes(
        layoutStore.gridDimensions.width,
        columns,
        sizingConfig
    );

    const createCard = (
        attorney: ICommonBankruptcyAttorney,
        onSelect: (id: string) => void,
        isSelected: boolean
    ) => {
        return (
            <ViewCard
                attorney={attorney}
                onSelect={onSelect}
                isSelected={isSelected}
            />
        );
    };

    return (
        <>
            <DataGrid<ICommonBankruptcyAttorney>
                items={attorneys}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                // CSV and filter
                csv={{ getItemArray: getItemArr }}
                // Actions
                toolbar={{
                    action: (
                        <CommonListActionRow
                            selections={selections}
                            editPermissions={BKReferencePermissions}
                            onDelete={commonBankruptcyAttorneyStore.deleteAttorney}
                            onDownload={commonBankruptcyAttorneyStore.downloadLabels}
                            isDownloading={commonBankruptcyAttorneyStore.isDownloadingLabels}
                            name="attorneys"
                            includeNewButton
                        />
                    )
                }}
                // Card view
                view={{ card: createCard }}
                // Selection and loading
                selection={{ selectionMode: 'multiselect', onSelect: setSelections, selections }}
                loading={{ isLoading: commonBankruptcyAttorneyStore.loading }}
            />
        </>
    );
};
export default observer(List);
