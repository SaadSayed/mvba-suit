import { Table } from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';
import TableHeader from './TableHeader';
import { IBankruptcyTaxRecord } from '../../../interfaces';
import TableRow from './TableRow';
import { useStore } from '../../../../../../app/stores/store';
import CalculateTaxes from './CalculateTaxes';
import EstimateTaxes from './EstimateTaxes';
import { useBankruptcyCaseStore } from '../../../../../../app/stores/bankruptcyCase/store';

interface IOwnProps {
    taxRecords: IBankruptcyTaxRecord[];
}

const TaxTable = (props: IOwnProps) => {
    const { propertyAccountStore } = useBankruptcyCaseStore();
    const { layoutStore } = useStore();
    return (
        <>
            {propertyAccountStore.data.canEdit &&
            !propertyAccountStore.data.isView ? (
                <>
                    <CalculateTaxes />
                    <EstimateTaxes />
                </>
            ) : (
                <></>
            )}

            <Table size={layoutStore.screenSize}>
                <TableHeader />
                {props.taxRecords.map((taxRecord, index) => (
                    <TableRow taxRecord={taxRecord} index={index} />
                ))}
            </Table>
        </>
    );
};
export default observer(TaxTable);
