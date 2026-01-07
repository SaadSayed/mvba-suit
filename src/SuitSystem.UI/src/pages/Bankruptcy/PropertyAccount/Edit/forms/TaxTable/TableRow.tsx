import {
    TableCell,
    TableCellLayout,
    TableRow
} from '@fluentui/react-components';
import { IBankruptcyTaxRecord } from '../../../interfaces';
import MoneyCell from '../../../../../../components/DataGrid/Components/MoneyCell';
import Form from '../../../../../../components/Form';
import { createId } from '../../../../../../app/stores/storage/generateId';
import { useBankruptcyCaseStore } from '../../../../../../app/stores/bankruptcyCase/store';
import { observer } from 'mobx-react-lite';
import RightAlign from '../../../../../../components/DataGrid/Components/RightAlign';
import { ReactNode } from 'react';
import DeleteTaxRecord from './DeleteTaxRecord';
import Debug from 'debug';
import { useStore } from '../../../../../../app/stores/store';
const log = Debug('components:Bankruptcy:PropertyAccount:TaxTable:Row.tsx');
interface IOwnProps {
    taxRecord: IBankruptcyTaxRecord;
    index: number;
}

const RowMoneyCell = ({
    item,
    isTotal,
}: {
    item: string;
    isTotal: boolean;
}) => {
    return (
        <>
            <TableCell
                style={{
                    fontWeight: isTotal ? 'bold' : 'normal'
                }}
            >
                <MoneyCell value={item} />
            </TableCell>
        </>
    );
};

const RowCell = ({ item, isTotal, action }: { item: string; isTotal: boolean, action?: ReactNode }) => {
    return (
        <>
            <TableCell
                style={{
                    fontWeight: isTotal ? 'bold' : 'normal'
                }}
            >
                <TableCellLayout>{item}</TableCellLayout>
                {action ? <>{action}</> : <></>}
            </TableCell>
        </>
    );
};

function subjurisdictionCell(taxRecord: IBankruptcyTaxRecord): string {
    if (taxRecord.isSubTotal) {
        return 'Year Total';
    } else if (taxRecord.isTotal) {
        return taxRecord.totalDescription;
    }
    return taxRecord.subjurisdiction.label;
}

function isTotal(taxRecord: IBankruptcyTaxRecord): boolean {
    return taxRecord.isSubTotal || taxRecord.isTotal;
}

function setFormWidth(size: 'small' | 'medium' | 'large'): string {
    switch (size) {
        case 'small':
            return '80px';
        case 'medium':
            return '135px';
        case 'large':
            return '180px';
        default:
            return '150px';
    }
}

const Row = (props: IOwnProps) => {
    const { taxRecord } = props;
    const { layoutStore } = useStore();
    const isTotalRow = isTotal(taxRecord);
    const { propertyAccountStore } = useBankruptcyCaseStore();
    const isView = propertyAccountStore.data.isView;
    log('Row: baseTax', taxRecord.baseTax)
    log('Row: record', taxRecord);

    return (
        <>
            <TableRow
                key={taxRecord.id ?? createId()} // Not all tax records have an id ¯\_(ツ)_/¯
            >
                <RowCell
                    isTotal={isTotalRow}
                    item={subjurisdictionCell(taxRecord)}
                    action={<DeleteTaxRecord taxRecord={taxRecord} />}
                />
                <RowCell isTotal={isTotalRow} item={taxRecord.taxYear} />
                {!isView && !isTotalRow ? (
                    <RightAlign>
                        <Form.Currency
                            label=""
                            formWidth={setFormWidth(layoutStore.fontSize)}
                            name={`TaxRecords.${props.index}.BaseTax`}
                        />
                    </RightAlign>
                ) : (
                    <RowMoneyCell
                        isTotal={isTotalRow}
                        item={taxRecord.baseTax}
                    />
                )}

                <RowMoneyCell
                    isTotal={isTotalRow}
                    item={taxRecord.maintenanceOperationsTax}
                />
                <RowMoneyCell
                    isTotal={isTotalRow}
                    item={taxRecord.interestSinkingTax}
                />
                <RowMoneyCell
                    isTotal={isTotalRow}
                    item={taxRecord.penaltyDue}
                />
                <RowMoneyCell
                    isTotal={isTotalRow}
                    item={taxRecord.interestDue}
                />
                <RowMoneyCell isTotal={isTotalRow} item={taxRecord.feeDue} />
                <RowMoneyCell isTotal={isTotalRow} item={taxRecord.totalDue} />
                {!isView && !isTotalRow ? (
                    <>
                        <Form.Checkbox
                            label=""
                            name={`TaxRecords.${props.index}.IsEstimate`}
                        />
                    </>
                ) : (
                    <RowCell
                        isTotal={isTotalRow}
                        item={taxRecord.isEstimate ? 'Yes' : ''}
                    />
                )}
            </TableRow>
        </>
    );
};
export default observer(Row);
