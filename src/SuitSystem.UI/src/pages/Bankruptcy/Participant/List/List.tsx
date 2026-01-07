import { observer } from 'mobx-react-lite';
import { IDataGridOptions } from '../../interfaces';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { useParams } from 'react-router-dom';
import { useState } from 'react';
import {
    createTableColumn,
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId
} from '@fluentui/react-components';
import { IBankruptcyParticipant } from '../interfaces';
import PageItemRoute from '../../../../components/layout/SideNav/Menu/PageItemRoute';
import { DataGrid } from '../../../../components/DataGrid';
import Card from './Card';
import { getItemArr } from './getItemArr';
import ContextButton from '../../../../components/ContextMenu/ContextButton';
import { DeleteButton } from '../../../../components/Toolbar/Components/DeleteButton';
import { CommonListActionRow } from '../../../../components/FormPage/common/CommonListActionRow';
import { ICommentConfig } from '../../../../components/layout/SideNav/PageWithPanelScroll';
import AlertPanel from '../../../../components/layout/Comment/AlertPanel';
import { useStore } from '../../../../app/stores/store';
import { calculateColumnSizes, createSizingConfig } from '../../../../components/DataGrid/ColumnSizing/columnSizing';

interface IOwnProps extends IDataGridOptions {
    participantList?: IBankruptcyParticipant[];
}

const List = ({
    participantList = [],
    autoResize = false,
    hideFilter = false,
    hideToolbar = false,
    hideMultiSelect = false,
    cardViewOnly = false
}: IOwnProps) => {
    const { id } = useParams<{ id: string }>();
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { participantStore, caseDetailsStore } = useBankruptcyCaseStore();
    const { layoutStore } = useStore();
    const list = participantList
        ? participantList
        : participantStore.participantList;
    const editPermissions = participantStore.data.canEdit;

    const { userStore } = useStore();
    const isAdmin = userStore.effectiveUserPermissions?.isAdmin;

    const columns: TableColumnDefinition<IBankruptcyParticipant>[] = [
        createTableColumn<IBankruptcyParticipant>({
            columnId: 'Type',
            compare: (a, b) =>
                a.participantType.label.localeCompare(b.participantType.label),
            renderHeaderCell: () => 'Type',
            renderCell: (participant) => {
                return (
                    <TableCellLayout truncate>
                        {participant.participantType.label}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyParticipant>({
            columnId: 'Name',
            compare: (a, b) => a.name.localeCompare(b.name),
            renderHeaderCell: () => 'Name',
            renderCell: (participant) => {
                return (
                    <TableCellLayout truncate>
                        <PageItemRoute
                            to={`/bankruptcy/${id}/participants/${participant.id}`}
                        >
                            {participant.name}
                        </PageItemRoute>
                        <TableCellActions>
                            <ContextButton
                                menuList={
                                    <>
                                        {editPermissions && (
                                            <>
                                                <DeleteButton
                                                    onClick={() =>
                                                        participantStore.deleteParticipant(
                                                            {
                                                                ids: [
                                                                    participant.id
                                                                ]
                                                            }
                                                        )
                                                    }
                                                    type="menu"
                                                    subtitle={`Are you sure you want to delete ${participant?.name}?`}
                                                />
                                            </>
                                        )}
                                    </>
                                }
                            />
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyParticipant>({
            columnId: 'CorporateTaxId',
            compare: (a, b) => a.corporateTaxId.localeCompare(b.corporateTaxId),
            renderHeaderCell: () => 'Corporate Tax ID',
            renderCell: (participant) => {
                return (
                    <TableCellLayout truncate>
                        {participant.corporateTaxId}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyParticipant>({
            columnId: 'SSN',
            compare: (a, b) => a.corporateTaxId.localeCompare(b.corporateTaxId),
            renderHeaderCell: () => 'SSN',
            renderCell: (participant) => {
                return (
                    <TableCellLayout truncate>
                        {participant.ssn}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyParticipant>({
            columnId: 'Address',
            compare: (a, b) =>
                a.address.singleLineAddress.localeCompare(
                    b.address.singleLineAddress
                ),
            renderHeaderCell: () => 'Address',
            renderCell: (participant) => {
                return (
                    <TableCellLayout truncate>
                        {participant.address.singleLineAddress}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyParticipant>({
            columnId: 'Phone',
            compare: (a, b) => a.phone.number.localeCompare(b.phone.number),
            renderHeaderCell: () => 'Phone',
            renderCell: (participant) => {
                return (
                    <TableCellLayout truncate>
                        {participant.phone.formattedNumber}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyParticipant>({
            columnId: 'Email',
            compare: (a, b) => a.email.localeCompare(b.email),
            renderHeaderCell: () => 'Email',
            renderCell: (participant) => {
                return (
                    <TableCellLayout truncate>
                        {participant.email}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyParticipant>({
            columnId: 'ServiceType',
            compare: (a, b) =>
                a.serviceType.label.localeCompare(b.serviceType.label),
            renderHeaderCell: () => 'Service Type',
            renderCell: (participant) => {
                return (
                    <TableCellLayout truncate>
                        {participant.serviceType.label}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyParticipant>({
            columnId: 'Alert',
            renderHeaderCell: () => 'Alert',
            renderCell: (participant) => {
                const commentConfig: ICommentConfig = {
                    path: `/bankruptcy/${participant.bankruptcyCaseId}/participants/${participant.id}`,
                    noTextFormatting: true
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

    const sizingConfig = createSizingConfig({
        fixedWidths: {
            Type: 100,
            Name: 300,
            Phone: 200
        },
        flexWeights: {
            Address: 0.75,
            ServiceType: 0.25
        },
        reserved: 200,
        minFlexWidth: 80
    });

    const columnSizingOptions = calculateColumnSizes(
        layoutStore.gridDimensions.width,
        columns,
        sizingConfig
    );

    const createCard = (
        participant: IBankruptcyParticipant,
        onSelect?: (id: string) => void,
        isSelected?: boolean
    ) => {
        if (hideMultiSelect) {
            return <Card participant={participant} />;
        }
        return (
            <Card
                participant={participant}
                onSelect={onSelect}
                isSelected={isSelected}
            />
        );
    };

    const columnConfig = {
        disableIds: ['Name'],
        hideIds: ['CorporateTaxId', 'SSN', 'Email', 'Alert']
    };

    return (
        <>
            <DataGrid<IBankruptcyParticipant>
                items={list}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                columnsConfig={columnConfig}
                view={{
                    card: createCard,
                    gridView: participantStore.gridView,
                    setGridView: participantStore.setGridView,
                    cardViewOnly           
                }}
                csv={{
                    getItemArray: getItemArr,
                    headers: [
                        'Type',
                        'Name',
                        'Corporate Tax ID',
                        'Address',
                        'Phone',
                        'Email',
                        'Service Type'
                    ],
                    fileName: `${caseDetailsStore.getCaseNumber(id as string)}-participants`,
                }}
                toolbar={{
                    action: (
                        <CommonListActionRow
                            selections={selections}
                            editPermissions={editPermissions}
                            onDelete={isAdmin ? participantStore.deleteParticipant : undefined}
                            name="participants(s)"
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
                loading={{ isLoading: participantStore.loading }}
                layout={{ autoResize }}
            />
        </>
    );
};
export default observer(List);
