import { TableHeader, TableHeaderCell } from '@fluentui/react-components';
import RightAlign from '../../../../../../components/DataGrid/Components/RightAlign';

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
                        fontWeight: 'bold',
                        textAlign: 'center'
                    }}
                >
                    <RightAlign>Base Tax</RightAlign>
                </TableHeaderCell>

                <TableHeaderCell
                    style={{
                        fontWeight: 'bold'
                    }}
                >
                    Delinquency Date
                </TableHeaderCell>
                <TableHeaderCell
                    style={{
                        fontWeight: 'bold'
                    }}
                >
                    <>Estimated</>
                </TableHeaderCell>
            </TableHeader>
        </>
    );
};
export default Header;
