import { IWorkOrderEvent } from '../../../interface';
import { Text } from '../../../../../../../components/typography/Text';

interface IOwnProps {
    workOrderEvent: IWorkOrderEvent;
}

const BankruptcySuitStatus = ({ workOrderEvent }: IOwnProps) => {
    const boolToIncludeExclude = (value: boolean) =>
        value ? 'include' : 'exclude';

    return (
        <>
            <Text>
                Bankruptcy Accounts ={' '}
                {boolToIncludeExclude(workOrderEvent.includeBankruptcyAccounts)}
            </Text>
            <br />
            <Text>Active Suits = {workOrderEvent.activeSuits.label}</Text>
            <br />
            <Text>Judgments = {workOrderEvent.judgments.label}</Text>
        </>
    );
};
export default BankruptcySuitStatus;
