import { CardPanel } from '../../../../../../../components/CasePanel';
import { IWorkOrderEvent } from '../../../interface';
import { Text } from '../../../../../../../components/typography/Text';

interface IOwnProps {
    workOrderEvent: IWorkOrderEvent;
}

const AccountsAndTaxRecords = ({ workOrderEvent }: IOwnProps) => {
    const boolToIncludeExclude = (value: boolean) =>
        value ? 'include' : 'exclude';

    return (
        <>
            <Text>
                Half Pay{' '}
                {workOrderEvent.halfPayType.value == 'taxrecords'
                    ? 'Tax Records'
                    : 'Accounts'}{' '}
                = {workOrderEvent.halfPayInclude.value}
            </Text>
            <br />
            <Text>
                Quarter Pay{' '}
                {workOrderEvent.quarterPayType.value == 'taxrecords'
                    ? 'Tax Records'
                    : 'Accounts'}{' '}
                = {workOrderEvent.quarterPayInclude.label}
            </Text>
            <br />
            <Text>
                Non-delinquent Tax Records ={' '}
                {boolToIncludeExclude(workOrderEvent.nonDelinquentTaxRecords)}{' '}
            </Text>
        </>
    );
};
export default AccountsAndTaxRecords;
