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
import ViewCard from './View/CardView';
import { getItemArr } from './View/getItemArr';
import { CommonListActionRow } from '../../../../components/FormPage/common/CommonListActionRow';
import { formatAddressAsString } from '../../../../app/utilities/address/formatAddressAsString';
import DataGridLink from '../../../../components/DataGrid/Components/DataGridLink';
import ContextButton from '../../../../components/ContextMenu/ContextButton';
import { CommonBankruptcyTrusteePath } from '../routes';
import ActionList from './View/ActionList';
import { ICommonBankruptcyTrustee } from '../interfaces';
import { useBankruptcyReferenceStore } from '../../../../app/stores/bankruptcyReferenceStore/store';
import { bankruptcyChangeDataPermissions } from '../../../../components/layout/Menu/ReferenceMenu/permissions';
import { useStore } from '../../../../app/stores/store';
import { calculateColumnSizes, createSizingConfig, ColumnSizingConfig } from '../../../../components/DataGrid/ColumnSizing/columnSizing';

const List = () => {
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { commonBankruptcyTrusteeStore } = useBankruptcyReferenceStore();
    const trustees: ICommonBankruptcyTrustee[] =
        commonBankruptcyTrusteeStore.trusteeList;

    const { userStore, layoutStore } = useStore();
    const { effectiveUserPermissions } = userStore;
    const BKReferencePermissions = bankruptcyChangeDataPermissions(
        effectiveUserPermissions
    );

    const columns: TableColumnDefinition<ICommonBankruptcyTrustee>[] = [
        createTableColumn<ICommonBankruptcyTrustee>({
            columnId: 'Name',
            compare: (a, b) => a.name.localeCompare(b.name),
            renderHeaderCell: () => 'Name',
            renderCell: (trustee) => {
                return (
                    <TableCellLayout>
                        <DataGridLink
                            to={`${CommonBankruptcyTrusteePath.List}/${trustee.id}`}
                        >
                            {trustee.name}
                        </DataGridLink>
                        <TableCellActions>
                            <ContextButton
                                menuList={<ActionList trustee={trustee} />}
                            />
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<ICommonBankruptcyTrustee>({
            columnId: 'Address',
            renderHeaderCell: () => 'Address',
            renderCell: (trustee) => {
                return (
                    <TableCellLayout truncate>
                        {formatAddressAsString(trustee.address)}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<ICommonBankruptcyTrustee>({
            columnId: 'Email',
            compare: (a, b) => a.fax.number.localeCompare(b.email),
            renderHeaderCell: () => 'Email',
            renderCell: (trustee) => (
                <TableCellLayout truncate>{trustee.email}</TableCellLayout>
            )
        }),
        createTableColumn<ICommonBankruptcyTrustee>({
            columnId: 'Phone',
            compare: (a, b) => a.phone.number.localeCompare(b.phone.number),
            renderHeaderCell: () => 'Phone',
            renderCell: (trustee) => (
                <TableCellLayout truncate>
                    {trustee.phone?.formattedNumber}
                </TableCellLayout>
            )
        }),
        createTableColumn<ICommonBankruptcyTrustee>({
            columnId: 'Fax',
            compare: (a, b) => a.fax.number.localeCompare(b.fax.number),
            renderHeaderCell: () => 'fax',
            renderCell: (trustee) => (
                <TableCellLayout truncate>
                    {trustee.fax?.formattedNumber}
                </TableCellLayout>
            )
        })
    ];
    const sizingConfig: ColumnSizingConfig<string> = createSizingConfig({
        fixedWidths: {
            Name: 200,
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
        trustee: ICommonBankruptcyTrustee,
        onSelect: (id: string) => void,
        isSelected: boolean
    ) => {
        return (
            <ViewCard
                trustee={trustee}
                onSelect={onSelect}
                isSelected={isSelected}
            />
        );
    };

    return (
        <>
            <DataGrid<ICommonBankruptcyTrustee>
                items={trustees}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                view={{ card: createCard }}
                csv={{ getItemArray: getItemArr }}
                toolbar={{
                    action: (
                        <CommonListActionRow
                            selections={selections}
                            editPermissions={BKReferencePermissions}
                            onDelete={commonBankruptcyTrusteeStore.deleteTrustee}
                            onDownload={commonBankruptcyTrusteeStore.downloadLabels}
                            isDownloading={commonBankruptcyTrusteeStore.isDownloadingLabels}
                            name="trustees"
                            includeNewButton
                        />
                    )
                }}
                selection={{ selectionMode: 'multiselect', onSelect: setSelections, selections }}
                loading={{ isLoading: commonBankruptcyTrusteeStore.loading }}
            />
        </>
    );
};
export default observer(List);
