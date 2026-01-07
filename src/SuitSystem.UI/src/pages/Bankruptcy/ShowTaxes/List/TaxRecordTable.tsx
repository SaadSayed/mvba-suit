import {
    createTableColumn,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId
} from '@fluentui/react-components';
import { ITaxRecord } from '../interfaces';
import { DataGrid } from '../../../../components/DataGrid';
import StatusBadge from './StatusBadge';
import RightAlign from '../../../../components/DataGrid/Components/RightAlign';
import MoneyCell from '../../../../components/DataGrid/Components/MoneyCell';
import { formatDate } from '../../../../app/utilities/date/formatDate';
import LinkSuitsButton from '../../LinkedSuits/Search/LinkSuitsButton';

export interface ITaxRecordTableProps {
    taxRecords: ITaxRecord[];
    selections: TableRowId[];
    setSelections: (selections: TableRowId[]) => void;
}

const TaxRecordTable = (props: ITaxRecordTableProps) => {
    if (!props.taxRecords || props.taxRecords.length === 0) {
        return <></>;
    }

    const columns: TableColumnDefinition<ITaxRecord>[] = [
        createTableColumn<ITaxRecord>({
            columnId: 'Subjurisdiction',
            compare: (a, b) =>
                a.subjurisdiction.label.localeCompare(b.subjurisdiction.label),
            renderHeaderCell: () => 'Subjurisdiction',
            renderCell: (item) => {
                return (
                    <TableCellLayout truncate>
                        {item.subjurisdiction.label}{' '}
                        <StatusBadge taxRecordState={item.taxRecordState} truncate />
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<ITaxRecord>({
            columnId: 'TaxYear',
            compare: (a, b) => a.taxYear.localeCompare(b.taxYear),
            renderHeaderCell: () => 'Tax Year',
            renderCell: (item) => <TableCellLayout>{item.taxYear}</TableCellLayout>
        }),
        createTableColumn<ITaxRecord>({
            columnId: 'CurrentBase',
            compare: (a, b) =>
                parseFloat(a.baseTax) - parseFloat(b.baseTax),
            renderHeaderCell: () => <RightAlign>Current Base </RightAlign>,
            renderCell: (item) => <MoneyCell value={item.baseTax} />
        }),
        createTableColumn<ITaxRecord>({
            columnId: 'UpdatedBase',
            compare: (a, b) =>
                parseFloat(a.updatedBaseTax) -
                parseFloat(b.updatedBaseTax),
            renderHeaderCell: () => <RightAlign>Updated Base </RightAlign>,
            renderCell: (item) => (
                <MoneyCell value={item.updatedBaseTax} />
            )
        }),
        createTableColumn<ITaxRecord>({
            columnId: 'UpdatedDelinquencyDate',
            compare: (a, b) =>
                new Date(a.delinquencyDate ?? 0).getTime() -
                new Date(b.delinquencyDate ?? 0).getTime(),
            renderHeaderCell: () => 'Updated Delinquency Date',
            renderCell: (item) => (
                <TableCellLayout truncate>
                    {formatDate(item.delinquencyDate ?? '')}
                </TableCellLayout>
            )
        })
    ];

    const columnSizingOptions = {
        Subjurisdiction: { idealWidth: 300, minWidth: 250, maxWidth: 250 },
        TaxYear: { minWidth: 100, maxWidth: 150 },
        CurrentBase: { minWidth: 100, maxWidth: 150 },
        UpdatedBase: { minWidth: 100, maxWidth: 150 },
        UpdatedDelinquencyDate: { idealWidth: 100, minWidth: 150, maxWidth: 200 }
    };

    return (
        <>
            <DataGrid<ITaxRecord>
                items={props.taxRecords}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                selection={{ selectionMode: 'multiselect', selections: props.selections, onSelect: props.setSelections }}
                filter={{ hideFilter: true }}
                toolbar={{ hideToolbar: true }}
                layout={{ autoResize: true }}
            />
        </>
    );
};
export default TaxRecordTable;
