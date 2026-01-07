import {
    createTableColumn,
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId
} from '@fluentui/react-components';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { IDataGridOptions } from '../../interfaces';
import { IBankruptcyAttorney } from '../interfaces';
import PageItemRoute from '../../../../components/layout/SideNav/Menu/PageItemRoute';
import { DataGrid } from '../../../../components/DataGrid';
import { getItemArr } from './getItemArr';
import { useParams } from 'react-router-dom';
import { observer } from 'mobx-react-lite';
import Card from './Card';
import { useState } from 'react';
import ContextButton from '../../../../components/ContextMenu/ContextButton';
import { DeleteButton } from '../../../../components/Toolbar/Components/DeleteButton';
import { CommonListActionRow } from '../../../../components/FormPage/common/CommonListActionRow';
import { create } from 'domain';
import { ICommentConfig } from '../../../../components/layout/SideNav/PageWithPanelScroll';
import AlertPanel from '../../../../components/layout/Comment/AlertPanel';
import { useStore } from '../../../../app/stores/store';
import { calculateColumnSizes, createSizingConfig, ColumnSizingConfig } from '../../../../components/DataGrid/ColumnSizing/columnSizing';

const List = ({
    autoResize = false,
    hideFilter = false,
    hideMultiSelect = false,
    hideToolbar = false
}: IDataGridOptions) => {
    const { id } = useParams<{ id: string }>();
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { attorneyStore, caseDetailsStore } = useBankruptcyCaseStore();
    const attorneys = attorneyStore.attorneyList;
    const editPermissions = attorneyStore.data.canEdit;

    const { userStore, layoutStore } = useStore();
    const isAdmin = userStore.effectiveUserPermissions?.isAdmin

    const columns: TableColumnDefinition<IBankruptcyAttorney>[] = [
        createTableColumn<IBankruptcyAttorney>({
            columnId: 'Name',
            compare: (a, b) => a.name.localeCompare(b.name),
            renderHeaderCell: () => 'Name',
            renderCell: (attorney) => {
                return (
                    <TableCellLayout truncate>
                        <PageItemRoute
                            to={`/bankruptcy/${id}/attorneys/${attorney.id}`}
                        >
                            {attorney.name}
                        </PageItemRoute>
                        <TableCellActions>
                            {attorneyStore.data.canEdit && (
                                <ContextButton
                                    menuList={
                                        <DeleteButton
                                            onClick={() =>
                                                attorneyStore.deleteAttorney({
                                                    ids: [attorney.id]
                                                })
                                            }
                                            type="menu"
                                            subtitle={`Are you sure you want to delete attorney ${attorney?.name}?`}
                                        />
                                    }
                                />
                            )}
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyAttorney>({
            columnId: 'Firm',
            compare: (a, b) => a.firmName.localeCompare(b.firmName),
            renderHeaderCell: () => 'Firm',
            renderCell: (attorney) => {
                return (
                    <TableCellLayout truncate>
                        {attorney.firmName}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyAttorney>({
            columnId: 'Address',
            compare: (a, b) =>
                a.address.singleLineAddress.localeCompare(
                    b.address.singleLineAddress
                ),
            renderHeaderCell: () => 'Address',
            renderCell: (attorney) => {
                return (
                    <TableCellLayout truncate>
                        {attorney.address.singleLineAddress}
                    </TableCellLayout>
                );
            }
        }),

        createTableColumn<IBankruptcyAttorney>({
            columnId: 'Phone',
            compare: (a, b) => a.phone.number.localeCompare(b.phone.number),
            renderHeaderCell: () => 'Phone',
            renderCell: (attorney) => {
                return (
                    <TableCellLayout truncate>
                        {attorney.phone.formattedNumber}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyAttorney>({
            columnId: 'Fax',
            compare: (a, b) => a.fax.number.localeCompare(b.fax.number),
            renderHeaderCell: () => 'Fax',
            renderCell: (attorney) => {
                return (
                    <TableCellLayout truncate>
                        {attorney.fax.formattedNumber}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyAttorney>({
            columnId: 'Email',
            compare: (a, b) => a.email.localeCompare(b.email),
            renderHeaderCell: () => 'Email',
            renderCell: (attorney) => {
                return (
                    <TableCellLayout truncate>{attorney.email}</TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyAttorney>({
            columnId: 'Alert',
            renderHeaderCell: () => 'Alert',
            renderCell: (attorney) => {
                const commentConfig: ICommentConfig = {
                    path: `/bankruptcy/${attorney.bankruptcyCaseId}/attorneys/${attorney.id}`
                    // noTextFormatting: true
                };
                return (
                    <TableCellLayout truncate>
                        <AlertPanel
                            commentConfig={commentConfig}
                            maxComments={1}
                        />
                    </TableCellLayout>
                );
            }
        })
    ];

    const sizingConfig: ColumnSizingConfig = createSizingConfig({
        fixedWidths: {
            Name: 200,
            Phone: 200,
            Email: 200,
        },
        flexWeights: {
            Firm: 0.5,
        }
    });

    const columnSizingOptions = calculateColumnSizes(
        layoutStore.gridDimensions.width,
        columns,
        sizingConfig
    );

    const createCard = (
        attorney: IBankruptcyAttorney,
        onSelect: (id: string) => void,
        isSelected: boolean
    ) => {
        if (hideMultiSelect) {
            return <Card attorney={attorney} />;
        }
        return (
            <Card
                attorney={attorney}
                onSelect={onSelect}
                isSelected={isSelected}
            />
        );
    };

    const columnConfig = {
        disableIds: ['Name'],
        hideIds: ['Fax', 'Address', 'Alert']
    };

    return (
        <DataGrid<IBankruptcyAttorney>
            items={attorneys}
            columns={columns}
            columnSizingOptions={columnSizingOptions}
            columnsConfig={columnConfig}
            view={{
                card: createCard,
                gridView: attorneyStore.gridView,
                setGridView: attorneyStore.setGridView,
            }}
            csv={{
                getItemArray: getItemArr,
                headers: ['Name', 'Firm', 'Address', 'Phone', 'Fax', 'Email'],
                fileName: `${caseDetailsStore.getCaseNumber(id as string)}-attorneys`,
            }}
            toolbar={{
                action: (
                    <CommonListActionRow
                        selections={selections}
                        editPermissions={editPermissions}
                        onDelete={isAdmin ? attorneyStore.deleteAttorney : undefined}
                        name="attorney(s)"
                        includeNewButton
                    />
                ),
                hideToolbar,
            }}
            filter={{ hideFilter }}
            selection={{
                selectionMode: hideMultiSelect ? undefined : 'multiselect',
                selections,
                onSelect: hideMultiSelect ? undefined : setSelections,
            }}
            loading={{ isLoading: attorneyStore.loading }}
            layout={{ autoResize }}
        />
    );
};
export default observer(List);
