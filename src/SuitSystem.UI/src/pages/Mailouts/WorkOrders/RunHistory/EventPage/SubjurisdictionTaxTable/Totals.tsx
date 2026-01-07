import { IWorkOrderEventTotals } from './Table';
import {
    TableBody,
    TableCell,
    TableRow,
    Table,
    TableHeader,
    TableHeaderCell,
    TableCellLayout
} from '@fluentui/react-components';
import { getRunType } from '../../getRunType';
import NumberCell from '../../../../../../components/DataGrid/Components/NumberCell';
import RightAlign from '../../../../../../components/DataGrid/Components/RightAlign';

const Totals = ({ totals }: { totals: IWorkOrderEventTotals }) => {
    return (
        <>
            <div style={{ height: '25px' }} />
            <Table
                arial-label="Default table"
                style={{ minWidth: '510px', maxWidth: '1200px', overflowX: 'hidden' }}
            >
                <TableHeader>
                    <TableRow>
                        <TableHeaderCell key={'transactionDate'}>
                            Transaction Date
                        </TableHeaderCell>
                        <TableHeaderCell
                            key={'runType'}
                            style={{ maxWidth: '100px' }}
                        >
                            Run Type
                        </TableHeaderCell>
                        <TableHeaderCell key={'dataload'}>
                            Data Load
                        </TableHeaderCell>
                        <TableHeaderCell
                            key={'envelops'}
                            style={{ maxWidth: '80px' }}
                        >
                            <RightAlign> Envelopes</RightAlign>
                        </TableHeaderCell>
                        <TableHeaderCell
                            key={'letters'}
                            style={{ maxWidth: '80px' }}
                        >
                            <RightAlign>Letters</RightAlign>
                        </TableHeaderCell>
                        <TableHeaderCell
                            key={'accounts'}
                            style={{ maxWidth: '80px' }}
                        >
                            <RightAlign>Accounts</RightAlign>
                        </TableHeaderCell>
                        <TableHeaderCell key={'baseTax'}>
                            <RightAlign>Total Base Tax</RightAlign>
                        </TableHeaderCell>
                        <TableHeaderCell key={'totalTax'}>
                            <RightAlign>Total Tax, P&I</RightAlign>
                        </TableHeaderCell>
                        <TableHeaderCell key={'spacer'}></TableHeaderCell>
                    </TableRow>
                </TableHeader>
                <TableBody>
                    <TableRow>
                        <TableCell>
                            <TableCellLayout>
                                {totals.transactionDate}
                            </TableCellLayout>
                        </TableCell>
                        <TableCell>
                            <TableCellLayout>
                                {getRunType(totals.runType)}
                            </TableCellLayout>
                        </TableCell>
                        <TableCell>
                            <TableCellLayout>{totals.dataLoad}</TableCellLayout>
                        </TableCell>
                        <TableCell>
                            <NumberCell value={totals.envelopes} />
                        </TableCell>
                        <TableCell>
                            <NumberCell value={totals.letters} />
                        </TableCell>
                        <TableCell>
                            <NumberCell value={totals.accounts} />
                        </TableCell>
                        <TableCell>
                            <RightAlign>{totals.totalBaseTax}</RightAlign>
                        </TableCell>
                        <TableCell>
                            <RightAlign>{totals.totalCalculatedTax}</RightAlign>
                        </TableCell>
                    </TableRow>
                </TableBody>
            </Table>
            <div style={{ height: '50px' }} />
        </>
    );
};
export default Totals;
