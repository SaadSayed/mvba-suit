import { TableRowId } from '@fluentui/react-components';
import { ITractTax } from '../interfaces';
import TractTaxCard from './TractTaxCard';

export interface ITractListProps {
    tracts: ITractTax[];
    selections: TableRowId[];
    setSelections: (selections: TableRowId[]) => void;
    hideAccountsWithoutRecords: boolean;
}

const TractList = (props: ITractListProps) => {
    return props.tracts.map((tract) => (
        <TractTaxCard
            selections={props.selections}
            setSelections={props.setSelections}
            key={tract.accountNumber}
            tract={tract}
            hideAccountsWithoutRecords={props.hideAccountsWithoutRecords}
        />
    ));
};
export default TractList;
