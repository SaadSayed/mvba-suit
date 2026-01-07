import { TableHeader, TableHeaderCell } from '@fluentui/react-components';
import RightAlign from '../../../../../../components/DataGrid/Components/RightAlign';

export const MoneyHeaderCell = ({ children }: { children: React.ReactNode }) => {
    return (
        <TableHeaderCell
            style={{
                maxWidth: '85px',
                textAlign: 'right',
                fontWeight: 'bold',
            }}
        >
            <RightAlign>{children}</RightAlign>
        </TableHeaderCell>
    );
};

const Header = () => {
    return (
        <>
            <TableHeader>
                <TableHeaderCell
                    style={{
                        minWidth: '150px',
                        width: '150px',
                         fontWeight: 'bold'
                    }}
                >
                    Subjurisdiction
                </TableHeaderCell>
                <TableHeaderCell
                    style={{
                        minWidth: '50px',
                        fontWeight: 'bold'
                    }}
                >
                    Tax Year
                </TableHeaderCell>
                       <MoneyHeaderCell>Base Tax</MoneyHeaderCell>
                <MoneyHeaderCell>M&O</MoneyHeaderCell>
                <MoneyHeaderCell>I&S</MoneyHeaderCell>
                <MoneyHeaderCell>Penalty</MoneyHeaderCell>
                <MoneyHeaderCell>Interest</MoneyHeaderCell>
                <MoneyHeaderCell>Fees</MoneyHeaderCell>
                <MoneyHeaderCell>Total</MoneyHeaderCell>
                <TableHeaderCell
                    style={{
                        
                        fontWeight: 'bold'
                    }}
                >Estimated</TableHeaderCell>
            </TableHeader>
        </>
    );
};
export default Header;
