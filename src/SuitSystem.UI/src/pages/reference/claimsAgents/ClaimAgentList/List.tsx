import {
    createTableColumn,
    Link,
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId
} from '@fluentui/react-components';
import { useState } from 'react';
import { useBankruptcyReferenceStore } from '../../../../app/stores/bankruptcyReferenceStore/store';
import { IClaimAgent } from '../interfaces';
import { ClaimAgentsPath } from '../routes';
import DataGridLink from '../../../../components/DataGrid/Components/DataGridLink';
import ContextButton from '../../../../components/ContextMenu/ContextButton';
import ActionList from './View/ActionList';
import ClaimAgentCard from './View/ClaimAgentCard';
import { getItemArr } from './View/getItemArr';
import { CommonListActionRow } from '../../../../components/FormPage/common/CommonListActionRow';
import { DataGrid } from '../../../../components/DataGrid';
import { observer } from 'mobx-react-lite';
import { bankruptcyChangeDataPermissions } from '../../../../components/layout/Menu/ReferenceMenu/permissions';
import { useStore } from '../../../../app/stores/store';
import { calculateColumnSizes, createSizingConfig, ColumnSizingConfig } from '../../../../components/DataGrid/ColumnSizing/columnSizing';

const List = () => {
    const { userStore, layoutStore } = useStore();
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { claimAgentStore } = useBankruptcyReferenceStore();
    const claimAgents = claimAgentStore.claimAgentList;
    const editPermissions = bankruptcyChangeDataPermissions(userStore.effectivePermissions);
    
    const columns: TableColumnDefinition<IClaimAgent>[] = [
        createTableColumn<IClaimAgent>({
            columnId: 'AgentName',
            compare: (a, b) => a.agentName.localeCompare(b.agentName),
            renderHeaderCell: () => 'Agent Name',
            renderCell: (agent) => {
                return (
                    <TableCellLayout>
                        <DataGridLink
                            to={`${ClaimAgentsPath.List}/${agent.id}`}
                        >
                            {agent.agentName}
                        </DataGridLink>
                        <TableCellActions>
                            <ContextButton
                                menuList={<ActionList claimAgent={agent} />}
                            />
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IClaimAgent>({
            columnId: 'MailingAddress',
            compare: (a, b) =>
                a.mailingAddress?.singleLineAddress?.localeCompare(
                    b.mailingAddress.singleLineAddress
                ),
            renderHeaderCell: () => 'Mailing Address',
            renderCell: (agent) => (
                <TableCellLayout truncate>
                    {agent.mailingAddress.singleLineAddress}
                </TableCellLayout>
            )
        }),
        createTableColumn<IClaimAgent>({
            columnId: 'ShippingAddress',
            compare: (a, b) =>
                a.shippingAddress?.singleLineAddress?.localeCompare(
                    b.shippingAddress.singleLineAddress
                ),
            renderHeaderCell: () => 'Shipping Address',
            renderCell: (agent) => (
                <TableCellLayout truncate>
                    {agent.shippingAddress.singleLineAddress}
                </TableCellLayout>
            )
        }),
        createTableColumn<IClaimAgent>({
            columnId: 'Phone',
            compare: (a, b) => a.phone.number.localeCompare(b.phone.number),
            renderHeaderCell: () => 'Phone',
            renderCell: (agent) => (
                <TableCellLayout truncate>
                    {agent.phone.formattedNumber}
                </TableCellLayout>
            )
        }),
        createTableColumn<IClaimAgent>({
            columnId: 'Website',
            compare: (a, b) => a.website.localeCompare(b.website),
            renderHeaderCell: () => 'Website',
            renderCell: (agent) => (
                <TableCellLayout truncate>
                    {agent.website ? (
                        <Link href={agent.website}>{agent.website}</Link>
                    ) : (
                        <></>
                    )}
                </TableCellLayout>
            )
        })
    ];
    const sizingConfig: ColumnSizingConfig<string> = createSizingConfig({
        fixedWidths: {
            AgentName: 250,
            Phone: 150,
        },
        flexWeights: {
            MailingAddress: 0.4,
            ShippingAddress: 0.4,
            Website: 0.2,
        },
    });

    const columnSizingOptions = calculateColumnSizes(
        layoutStore.gridDimensions.width,
        columns,
        sizingConfig
    );

    const createCard = (
        agent: IClaimAgent,
        onSelect: (id: string) => void,
        isSelected: boolean
    ) => {
        return (
            <ClaimAgentCard
                agent={agent}
                onSelect={onSelect}
                isSelected={isSelected}
            />
        );
    };

    return (
        <>
            <DataGrid<IClaimAgent>
                items={claimAgents}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                view={{ card: createCard }}
                csv={{ getItemArray: getItemArr }}
                toolbar={{
                    action: (
                        <CommonListActionRow
                            selections={selections}
                            editPermissions={editPermissions}
                            onDelete={claimAgentStore.deleteClaimAgent}
                            onDownload={claimAgentStore.downloadLabels}
                            isDownloading={claimAgentStore.isDownloadingLabels}
                            name="claims agent"
                            includeNewButton
                        />
                    )
                }}
                selection={{ selectionMode: 'multiselect', selections, onSelect: setSelections }}
                loading={{ isLoading: claimAgentStore.loading }}
            />
        </>
    );
};
export default observer(List);
