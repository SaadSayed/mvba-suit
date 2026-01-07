import {
    InfoLabel,
    Table,
    TableBody,
    TableCell,
    TableCellLayout,
    TableHeader,
    TableHeaderCell,
    TableRow,
    makeStyles
} from '@fluentui/react-components';
import Form from '../../../../../../../components/Form';
import useFormContext from '../../../../../../../hooks/useFormContext';
import { IListOption } from '../../../../../../../app/interfaces/IListOption';

export interface IInputTableItem {
    propertyType: string;
    before: string;
    after: string;
}
interface IOwnProps {
    rows: IInputTableItem[];
}

const useStyles = makeStyles({
    input: {
        width: '300px',
        marginTop: '5px'
    },
    left: {
        textAlign: 'right',
    },
    hide: {
        display: 'none'
    }
});

const InputTable = ({ rows }: IOwnProps) => {
    const columns = [
        { columnKey: 'propertyType', label: 'Property Type' },
        {
            columnKey: 'taxBefore',
            label: 'Tax Before Year',
            info: {
                label: <InfoLabel info={'taxes cannot be before this year'} />
            }
        },
        {
            columnKey: 'taxAfter',
            label: 'Tax After Year',
            info: {
                label: <InfoLabel info={'taxes must be after this year'} />
            }
        }
    ];
    const styles = useStyles();

    return (
        <>
            <Table arial-label="Default table" size="small">
                <TableHeader>
                    <TableRow>
                        {columns.map((column) => (
                            <TableHeaderCell key={column.columnKey}>
                                {column.label} {column.info?.label}
                            </TableHeaderCell>
                        ))}
                    </TableRow>
                </TableHeader>
                <TableBody>
                    {rows.map((item) => (
                        <TableRow key={item.propertyType}
                           
                        >
                            <TableCell>
                                <TableCellLayout className={styles.left}>
                                    {item.propertyType}
                                </TableCellLayout>
                            </TableCell>
                            <TableCell>
                                <TableCellLayout className={styles.input}>
                                    <Form.Input
                                        formWidth={'60px'}
                                        label=""
                                        aria-label={`${item.propertyType}TaxBefore`}
                                        name={item.before}
                                    />
                                </TableCellLayout>
                            </TableCell>
                            <TableCell>
                            <TableCellLayout className={styles.input}>
                                    <Form.Input
                                        formWidth={'60px'}
                                        label=""
                                        aria-label={`${item.propertyType}TaxAfter`}
                                        name={item.after}
                                    />
                                </TableCellLayout>
                            </TableCell>
                        </TableRow>
                    ))}
                </TableBody>
            </Table>
        </>
    );
};
export default InputTable;
