import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../../../app/stores/bankruptcyCase/store';
import {
    createTableColumn,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId
} from '@fluentui/react-components';
import { IBankruptcyClaim } from '../../../interfaces';
import DataGridDate from '../../../../../../components/DataGrid/Components/DataGridDate';
import MoneyCell from '../../../../../../components/DataGrid/Components/MoneyCell';
import { DataGrid } from '../../../../../../components/DataGrid';
import { useParams } from "react-router-dom";
import { getItemArr } from './getItemArr';
import { useEffect, useState } from 'react';
import RightAlign from '../../../../../../components/DataGrid/Components/RightAlign';
import Card from './Card';

interface IClaimHistoryListProps {
    claimIds?: string[];
}

const List = (props: IClaimHistoryListProps) => {
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { claimantStore, claimStore } = useBankruptcyCaseStore();
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    const [claims, setClaims] = useState<IBankruptcyClaim[]>([]);

    useEffect(() => {
        const fetchList = async () => {
            if (props.claimIds) {
                const response = await claimStore.claimList(props.claimIds);
                setClaims(response);
            }
        };
        fetchList();
    }, [props.claimIds]);

    const columns: TableColumnDefinition<IBankruptcyClaim>[] = [
        createTableColumn<IBankruptcyClaim>({
            columnId: 'Event',
            compare: (a, b) =>
                a.event.document.label.localeCompare(b.event.document.label),
            renderHeaderCell: () => 'Event',
            renderCell: (claim) => {
                return (
                    <TableCellLayout truncate>
                        {claim.event.document.label}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyClaim>({
            columnId: 'PropertyAccount',
            renderHeaderCell: () => 'Property Account',
            renderCell: (claim) => {
                return (
                    <TableCellLayout truncate>
                        {claim.bankruptcyPropertyAccount?.label}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyClaim>({
            columnId: 'CreateDate',
            compare: (a, b) =>
                new Date(a.event.createDate).getTime() -
                new Date(b.event.createDate).getTime(),
            renderHeaderCell: () => 'Create Date',
            renderCell: (claim) => {
                return (
                    <TableCellLayout truncate>
                        <DataGridDate date={claim.event.createDate} />
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyClaim>({
            columnId: 'BaseTax',
            compare: (a, b) => a.baseTax.localeCompare(b.baseTax),
            renderHeaderCell: () => {
                return <RightAlign> Base Tax</RightAlign>;
            },
            renderCell: (claim) => {
                return <MoneyCell value={claim.baseTax} />;
            }
        }),
        createTableColumn<IBankruptcyClaim>({
            columnId: 'TotalDue ',
            compare: (a, b) => a.totalDue.localeCompare(b.totalDue),
            renderHeaderCell: () => {
                return <RightAlign> Total Due </RightAlign>;
            },
            renderCell: (claim) => {
                return <MoneyCell value={claim.totalDue} />;
            }
        }),
        createTableColumn<IBankruptcyClaim>({
            columnId: 'YearsDue ',
            compare: (a, b) => a.yearsDue.localeCompare(b.yearsDue),
            renderHeaderCell: () => 'Years Due',
            renderCell: (claim) => {
                return (
                    <TableCellLayout truncate>{claim.yearsDue}</TableCellLayout>
                );
            }
        }),
        createTableColumn<IBankruptcyClaim>({
            columnId: 'EstimatedYears',
            compare: (a, b) => a.estimatedYears.localeCompare(b.estimatedYears),
            renderHeaderCell: () => 'Estimated Years',
            renderCell: (claim) => {
                return (
                    <TableCellLayout truncate>
                        {claim.estimatedYears}
                    </TableCellLayout>
                );
            }
        })
    ];

    const columnSizingOptions = {
        Event: {
            idealWidth: 150
        },
        PropertyAccount: {
            idealWidth: 100
        },
        CreateDate: {
            idealWidth: 100
        },
        BaseTax: {
            idealWidth: 100
        },
        TotalDue: {
            idealWidth: 60
        },
        YearsDue: {
            idealWidth: 60
        },
        EstimatedYears: {
            idealWidth: 60
        }
    };

    const createCard = (
        claim: IBankruptcyClaim,
        onSelect: (id: string) => void,
        isSelected: boolean
    ) => {
        return (
            <Card claim={claim} onSelect={onSelect} isSelected={isSelected} />
        );
    };

    return (
        <DataGrid<IBankruptcyClaim>
            items={claims}
            columns={columns}
            columnSizingOptions={columnSizingOptions}
            view={{ card: createCard }}
            csv={{ getItemArray: getItemArr }}
            selection={{ selectionMode: 'multiselect', selections, onSelect: setSelections }}
            loading={{ isLoading: claimantStore.loading }}
            layout={{ autoResize: true }}
        />
    );
};
export default observer(List);
