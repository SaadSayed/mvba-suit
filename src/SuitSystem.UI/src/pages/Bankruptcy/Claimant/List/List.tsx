import {
    createTableColumn,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId
} from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';
import { useState } from 'react';
import { useParams } from 'react-router-dom';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { IBankruptcyClaimant } from '../interfaces';
import PageItemRoute from '../../../../components/layout/SideNav/Menu/PageItemRoute';
import { DataGrid } from '../../../../components/DataGrid';
import NewLinkButton from '../../../../components/buttons/NewLinkButton';
import { IDataGridOptions } from '../../interfaces';
import { getItemArr } from './getItemArr';
import Card from './Card';
import { CommonListActionRow } from '../../../../components/FormPage/common/CommonListActionRow';
import { ICommentConfig } from '../../../../components/layout/SideNav/PageWithPanelScroll';
import AlertPanel from '../../../../components/layout/Comment/AlertPanel';
import { formatDate } from '../../../../app/utilities/date/formatDate';
import { formatCurrency } from '../../../../components/Form/Currency/CurrencyInput';
import RightAlign from '../../../../components/DataGrid/Components/RightAlign';
import MoneyCell from '../../../../components/DataGrid/Components/MoneyCell';
import { useStore } from '../../../../app/stores/store';
import { calculateColumnSizes, createSizingConfig, ColumnSizingConfig } from '../../../../components/DataGrid/ColumnSizing/columnSizing';

interface IOwnProps extends IDataGridOptions {
    claimantList?: IBankruptcyClaimant[];
}

const List = ({
    autoResize = false,
    hideFilter = false,
    hideMultiSelect = false,
    claimantList = undefined,
    hideToolbar = false
}: IOwnProps) => {
    const { id } = useParams<{ id: string }>();
    const [selections, setSelections] = useState<TableRowId[]>([]);

    const { claimantStore, caseDetailsStore } = useBankruptcyCaseStore();
    const claimants = claimantList ? claimantList : claimantStore.claimantList;
    const editPermissions = claimantStore.data.canEdit;

    const { userStore, layoutStore } = useStore();
    const isAdmin = userStore.effectiveUserPermissions?.isAdmin;

    const columns: TableColumnDefinition<IBankruptcyClaimant>[] = [
        createTableColumn<IBankruptcyClaimant>({
            columnId: 'Jurisdiction',
            compare: (a, b) =>
                a.jurisdiction.label.localeCompare(b.jurisdiction.label),
            renderHeaderCell: () => 'Jurisdiction',
            renderCell: (claimant) => {
                return (
                    <PageItemRoute
                        to={`/bankruptcy/${id}/claimants/${claimant.id}`}
                    >
                        {claimant.jurisdiction.label}
                    </PageItemRoute>
                );
            }
        }),
        createTableColumn<IBankruptcyClaimant>({
            columnId: 'NoticeOfAppearance',
            //compare: (a, b) => a.clientNoticeStatus.label.localeCompare(b.clientNoticeStatus.label),
            renderHeaderCell: () => 'Notice of Appearance',
            renderCell: (claimant) => {
                const noticeOfAppearance =
                    claimant.summaries.length > 0
                        ? claimant.summaries.find(
                              (s) => s.label === 'Notice of Appearance'
                          )
                        : undefined;
                return (
                    <TableCellLayout truncate>
                        {noticeOfAppearance
                            ? formatDate(noticeOfAppearance.eventDate)
                            : ''}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyClaimant>({
            columnId: 'ProofOfClaim',
            //compare: (a, b) => a.clientNoticeStatus.label.localeCompare(b.clientNoticeStatus.label),
            renderHeaderCell: () => 'Proof of Claim',
            renderCell: (claimant) => {
                const proofOfClaim =
                    claimant.summaries.length > 0
                        ? claimant.summaries.find(
                              (s) => s.label === 'Proof of Claim'
                          )
                        : undefined;
                return (
                    <TableCellLayout truncate>
                        {proofOfClaim ? formatDate(proofOfClaim.eventDate) : ''}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyClaimant>({
            columnId: 'ProofOfClaimBaseTax',
            //compare: (a, b) => a.clientNoticeStatus.label.localeCompare(b.clientNoticeStatus.label),
            renderHeaderCell: () => <RightAlign>Proof of Claim BT</RightAlign>,
            renderCell: (claimant) => {
                const proofOfClaim =
                    claimant.summaries.length > 0
                        ? claimant.summaries.find(
                              (s) => s.label === 'Proof of Claim'
                          )
                        : undefined;
                return <MoneyCell value={proofOfClaim?.baseTax ?? ''} />;
            }
        }),
        createTableColumn<IBankruptcyClaimant>({
            columnId: 'ProofOfClaimTotalAmountClaimed',
            //compare: (a, b) => a.clientNoticeStatus.label.localeCompare(b.clientNoticeStatus.label),
            renderHeaderCell: () => <RightAlign>Proof of Claim TD</RightAlign>,
            renderCell: (claimant) => {
                const proofOfClaim =
                    claimant.summaries.length > 0
                        ? claimant.summaries.find(
                              (s) => s.label === 'Proof of Claim'
                          )
                        : undefined;
                return (
                    <MoneyCell value={proofOfClaim?.totalAmountClaimed ?? ''} />
                );
            }
        }),

        createTableColumn<IBankruptcyClaimant>({
            columnId: 'AdminExpenseClaim',
            //compare: (a, b) => a.clientNoticeStatus.label.localeCompare(b.clientNoticeStatus.label),
            renderHeaderCell: () => 'Admin Expense Claim',
            renderCell: (claimant) => {
                const AdminExpenseClaim =
                    claimant.summaries.length > 0
                        ? claimant.summaries.find(
                              (s) => s.label === 'Admin Expense Claim'
                          )
                        : undefined;
                return (
                    <TableCellLayout truncate>
                        {AdminExpenseClaim
                            ? formatDate(AdminExpenseClaim.eventDate)
                            : ''}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyClaimant>({
            columnId: 'AdminBaseTax',
            //compare: (a, b) => a.clientNoticeStatus.label.localeCompare(b.clientNoticeStatus.label),
            renderHeaderCell: () => <RightAlign>Admin BT</RightAlign>,
            renderCell: (claimant) => {
                const AdminExpenseClaim =
                    claimant.summaries.length > 0
                        ? claimant.summaries.find(
                              (s) => s.label === 'Admin Expense Claim'
                          )
                        : undefined;
                return <MoneyCell value={AdminExpenseClaim?.baseTax ?? ''} />;
            }
        }),
        createTableColumn<IBankruptcyClaimant>({
            columnId: 'AdminTotalAmountClaimed',
            //compare: (a, b) => a.clientNoticeStatus.label.localeCompare(b.clientNoticeStatus.label),
            renderHeaderCell: () => <RightAlign>Admin TD</RightAlign>,
            renderCell: (claimant) => {
                const AdminExpenseClaim =
                    claimant.summaries.length > 0
                        ? claimant.summaries.find(
                              (s) => s.label === 'Admin Expense Claim'
                          )
                        : undefined;
                return (
                    <MoneyCell
                        value={AdminExpenseClaim?.totalAmountClaimed ?? ''}
                    />
                );
            }
        }),

        createTableColumn<IBankruptcyClaimant>({
            columnId: 'NoticeStatus',
            compare: (a, b) =>
                a.clientNoticeStatus.label.localeCompare(
                    b.clientNoticeStatus.label
                ),
            renderHeaderCell: () => 'Notice Status',
            renderCell: (claimant) => {
                return (
                    <TableCellLayout truncate>
                        {claimant.clientNoticeStatus.label}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyClaimant>({
            columnId: 'Alert',
            renderHeaderCell: () => 'Alert',
            renderCell: (claimant) => {
                const commentConfig: ICommentConfig = {
                    path: `/bankruptcy/${claimant.bankruptcyCaseId}/claimants/${claimant.id}`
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
            Jurisdiction: 300,
            NoticeOfAppearance: 150,
            ProofOfClaim: 150,
            ProofOfClaimBaseTax: 100,
            ProofOfClaimTotalAmountClaimed: 100,
            AdminExpenseClaim: 150,
            AdminBaseTax: 100,
            AdminTotalAmountClaimed: 100,
            NoticeStatus: 150,
        },
        flexWeights: {
            Alert: 1.0
        }
    });

    const columnSizingOptions = calculateColumnSizes(
        layoutStore.gridDimensions.width,
        columns,
        sizingConfig
    );

    const columnConfig = {
        disableIds: ['Jurisdiction'],
        hideIds: [
            'ProofOfClaimTotalAmountClaimed',
            'ProofOfClaimBaseTax',
            'AdminBaseTax',
            'AdminTotalAmountClaimed',
            'NoticeStatus'
        ]
    };

    const createCard = (
        claimant: IBankruptcyClaimant,
        onSelect: (id: string) => void,
        isSelected: boolean
    ) => {
        if (hideMultiSelect) {
            return <Card claimant={claimant} />;
        }
        return (
            <Card
                claimant={claimant}
                onSelect={onSelect}
                isSelected={isSelected}
            />
        );
    };

    return (
        <>
            <DataGrid<IBankruptcyClaimant>
                items={claimants}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                columnsConfig={columnConfig}
                view={{
                    card: createCard,
                    gridView: claimantStore.gridView,
                    setGridView: claimantStore.setGridView,
                }}
                csv={{
                    getItemArray: getItemArr,
                    headers: [
                        'Jurisdiction',
                        'Notice of Appearance',
                        'Proof of Claim',
                        'Proof of Claim BT',
                        'Proof of Claim TD',
                        'Admin Expense Claim',
                        'Admin BT',
                        'Admin TD',
                        'Notice Status'
                    ],
                    fileName: `${caseDetailsStore.getCaseNumber(id as string)}-claimants`,
                }}
                toolbar={{
                    action: (
                        editPermissions ? (
                            <CommonListActionRow
                                selections={selections}
                                editPermissions={editPermissions}
                                onDelete={isAdmin ? claimantStore.deleteClaimant : undefined}
                                name="bankruptcy claimant(s)"
                                includeNewButton
                            />
                        ) : undefined
                    ),
                    hideToolbar,
                }}
                filter={{ hideFilter }}
                selection={{
                    selectionMode: hideMultiSelect ? undefined : 'multiselect',
                    selections,
                    onSelect: hideMultiSelect ? undefined : setSelections,
                }}
                loading={{ isLoading: claimantStore.loading }}
                layout={{ autoResize }}
            />
        </>
    );
};
export default observer(List);
