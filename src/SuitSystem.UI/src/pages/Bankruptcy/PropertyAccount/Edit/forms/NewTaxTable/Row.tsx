import {
    TableCell,
    TableCellLayout,
    TableRow
} from '@fluentui/react-components';
import { ISubjurisdiction } from '../../../../../../app/api/lists/getSubjurisdictionList';
import Form from '../../../../../../components/Form';
import CenterAlign from '../../../../../../components/DataGrid/Components/CenterAlign';
import RightAlign from '../../../../../../components/DataGrid/Components/RightAlign';
interface IOwnProps {
    subjurisdiction: ISubjurisdiction;
    index: number;
}

const Row = (props: IOwnProps) => {
    const { subjurisdiction } = props;

    return (
        <TableRow key={subjurisdiction.id}>
            <TableCell>
                <TableCellLayout>{subjurisdiction.displayName}</TableCellLayout>
                <div style={{ display: 'none' }}>
                    <Form.Input
                        name={`NewTaxRecords.${props.index}.SubjurisdictionKey`}
                        label={''}
                        formWidth={'0px'}
                    />
                </div>
            </TableCell>
            <TableCell>
                <RightAlign>
                    <Form.Currency
                        label=""
                        formWidth={'125px'}
                        name={`NewTaxRecords.${props.index}.BaseTax`}
                    />
                </RightAlign>
            </TableCell>
            <TableCell>
                <TableCellLayout>
                    <CenterAlign>
                        <Form.Date
                            label=""
                            formWidth={'125px'}
                            name={`NewTaxRecords.${props.index}.DelinquencyDate`}
                        />
                    </CenterAlign>
                </TableCellLayout>
            </TableCell>
            <TableCell>
                <TableCellLayout>
                    <Form.Checkbox
                        label=""
                        name={`NewTaxRecords.${props.index}.IsEstimate`}
                    />
                </TableCellLayout>
            </TableCell>
        </TableRow>
    );
};
export default Row;
