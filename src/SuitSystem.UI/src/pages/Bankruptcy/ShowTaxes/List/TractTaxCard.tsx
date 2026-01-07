import { ITractTax } from '../interfaces';
import Card from '../../../../components/ViewCard';
import {
    Table,
    TableBody,
    TableCell,
    TableHeader,
    TableRow,
    TableRowId
} from '@fluentui/react-components';
import TaxRecordTable from './TaxRecordTable';
import AccountMessage from './AccountMessage';
import { useStore } from '../../../../app/stores/store';
import { observer } from 'mobx-react-lite';

import PageItemLink from '../../../../components/layout/SideNav/Menu/PageItemLink';
import PageItemRoute from '../../../../components/layout/SideNav/Menu/PageItemRoute';
import { useParams } from 'react-router-dom';

export interface TractTaxCardProps {
    tract: ITractTax;
    selections: TableRowId[];
    setSelections: (selections: TableRowId[]) => void;
    hideAccountsWithoutRecords: boolean;
}

const TractTaxCard = (props: TractTaxCardProps) => {
    const { layoutStore } = useStore();
    const { id } = useParams<{ id: string }>();

    return (
        <>
            {props.tract.propertyAccounts.map((pa) => {
                if (
                    props.hideAccountsWithoutRecords &&
                    (!pa.taxRecord || pa.taxRecord.length === 0)
                ) {
                    return <></>;
                }
                return <Card
                    title={props.tract.description}
                    style={{
                        width: layoutStore.contentDimensions.width - 16,
                        margin: '8px'
                    }}
                >
                    <Table>
                        <TableHeader>
                            <TableRow>
                                <TableCell
                                    style={{
                                        width: '250px'
                                    }}
                                >
                                    Account Number
                                </TableCell>
                                <TableCell>Jurisdiction</TableCell>
                                <TableCell>Dataload Date</TableCell>
                            </TableRow>
                        </TableHeader>
                        <TableBody>
                            <TableRow>
                                <TableCell>
                                    <PageItemRoute
                                        //href={`/#/account/${pa.enterpriseAccountNumber}/details`}
                                         to={`/bankruptcy/${id}/tracts/${props.tract.id}/property-accounts/${pa.id}`} 
                                    >
                                        {pa.accountNumber}
                                    </PageItemRoute>
                                </TableCell>
                                <TableCell>{pa.jurisdiction.label}</TableCell>
                                <TableCell>{pa.dataloadDate}</TableCell>
                            </TableRow>
                        </TableBody>
                    </Table>
                    <AccountMessage
                        key={pa.id}
                        title={pa.accountNumber}
                        messageType={pa.message}
                    />
                    <TaxRecordTable
                        taxRecords={pa.taxRecord}
                        selections={props.selections}
                        setSelections={props.setSelections}
                        key={pa.id}
                    />
                    <div
                        style={{
                            height: '28px'
                        }}
                    />
                </Card>
            
            })}
        </>
    );
};
export default observer(TractTaxCard);
