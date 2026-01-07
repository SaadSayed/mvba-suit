import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import {
    createTableColumn,
    Link,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId,
    Tooltip
} from '@fluentui/react-components';
import { IBankruptcyPropertyAccount } from '../interfaces';
import MoneyCell from '../../../../components/DataGrid/Components/MoneyCell';
import { calculateTotalTax } from './calculateTotalTax';
import RightAlign from '../../../../components/DataGrid/Components/RightAlign';
import { DataGrid } from '../../../../components/DataGrid';
import PageItemRoute from '../../../../components/layout/SideNav/Menu/PageItemRoute';
import { useParams } from 'react-router-dom';
import { IDataGridOptions } from '../../interfaces';
import { getItemArr } from './getItemArr';
import { CommonListActionRow } from '../../../../components/FormPage/common/CommonListActionRow';
import { useState } from 'react';
import SplitAction from './Split/SplitAction';
import { LinkIcon } from '../../../../components/icons';
import NewPropertyAccountButton from '../NewPropertyAccountButton';
import { useStore } from '../../../../app/stores/store';
import { calculateColumnSizes, createSizingConfig, ColumnSizingConfig } from '../../../../components/DataGrid/ColumnSizing/columnSizing';
import { View } from '../../../../components/Form/Select/View';

const List = (props: IDataGridOptions) => {
    const { propertyAccountStore } = useBankruptcyCaseStore();
    const accounts = propertyAccountStore.accountList;
    const editPermissions = propertyAccountStore.data.canEdit;
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    const { userStore, layoutStore } = useStore();
    const isAdmin = userStore.effectiveUserPermissions?.isAdmin;

    const columns: TableColumnDefinition<IBankruptcyPropertyAccount>[] = [
        createTableColumn<IBankruptcyPropertyAccount>({
            columnId: 'AccountNumber',
            compare: (a, b) => a.accountNumber.localeCompare(b.accountNumber),
            renderHeaderCell: () => 'Account Number',
            renderCell: (account) => {
                return (
                    <TableCellLayout>
                        <PageItemRoute
                            to={`/bankruptcy/${id}/tracts/${account.tractId}/property-accounts/${account.id}`}
                        >
                            {account.accountNumber}
                        </PageItemRoute>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyPropertyAccount>({
            columnId: 'GeoNumber',
            compare: (a, b) => a.geoNumber.localeCompare(b.geoNumber),
            renderHeaderCell: () => 'Geo Number',
            renderCell: (account) => {
                return (
                    <TableCellLayout truncate>
                        {account.geoNumber}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyPropertyAccount>({
            columnId: 'Jurisdiction',
            compare: (a, b) =>
                a.jurisdiction.label.localeCompare(b.jurisdiction.label),
            renderHeaderCell: () => 'Jurisdiction',
            renderCell: (account) => {
                return (
                    <TableCellLayout>
                        {account.jurisdiction.label}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyPropertyAccount>({
            columnId: 'TotalTax',
            renderHeaderCell: () => {
                return <RightAlign>Total Tax</RightAlign>;
            },
            renderCell: (account) => {
                return (
                    <MoneyCell value={calculateTotalTax(account.taxRecords)} />
                );
            }
        }),
        createTableColumn<IBankruptcyPropertyAccount>({
            columnId: 'ViewAccountDetails',
            renderHeaderCell: () => '',
            renderCell: (account) => {
                return (
                    <TableCellLayout>
                        {account.enterprisePropertyAccountId ? (
                            <Tooltip
                                content={`View Account Details ${account.enterprisePropertyAccountId}`}
                                relationship="label"
                            >
                                <Link
                                    href={`/#/account/${account.enterprisePropertyAccountId}/details`}
                                    target="_blank"
                                >
                                    <LinkIcon fontSize={16} />
                                </Link>
                            </Tooltip>
                        ) : (
                            <></>
                        )}
                    </TableCellLayout>
                );
            }
        })
    ];

    const sizingConfig: ColumnSizingConfig = createSizingConfig({
        fixedWidths: {
            AccountNumber: 150,
            GeoNumber: 150,
            Jurisdiction: 150,
            TotalTax: 100,
            ViewAccountDetails: 50,
        }
    });
    const columnSizingOptions = calculateColumnSizes(
        layoutStore.gridDimensions.width,
        columns,
        sizingConfig
    );

    return (
        <>
            <DataGrid<IBankruptcyPropertyAccount>
                items={accounts}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                csv={{ getItemArray: getItemArr }}
                toolbar={{
                    action: (
                        <CommonListActionRow
                            selections={selections}
                            editPermissions={editPermissions}
                            onDelete={isAdmin ? propertyAccountStore.deleteAccount : undefined}
                            name="property account"
                            action={
                                editPermissions ? (
                                    <>
                                        <NewPropertyAccountButton />
                                        <SplitAction propertyAccountIds={selections as string[]} />
                                    </>
                                ) : undefined
                            }
                        />
                    ),
                    hideToolbar: props.hideToolbar,
                }}
                filter={{ hideFilter: props.hideFilter }}
                selection={{ selectionMode: props.hideMultiSelect ? undefined : 'multiselect', selections, onSelect: props.hideMultiSelect ? undefined : setSelections }}
                loading={{ isLoading: propertyAccountStore.loading }}
                layout={{ autoResize: props.autoResize }}
            />
        </>
    );
};
export default observer(List);
