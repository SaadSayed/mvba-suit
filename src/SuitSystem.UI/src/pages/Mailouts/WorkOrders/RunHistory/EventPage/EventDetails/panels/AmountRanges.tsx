import { IWorkOrderEvent } from '../../../interface';
import { Text } from '../../../../../../../components/typography/Text';
import { formatAsCurrency } from '../../../../../../../app/utilities/text/formatAsCurrency';

interface IOwnProps {
    workOrderEvent: IWorkOrderEvent;
}

const AmountRanges = ({ workOrderEvent }: IOwnProps) => {
    return (
        <>
            <Text>
                Total due greater than or equal to{' '}
                {formatAsCurrency(workOrderEvent.taxAmountGreaterThan ?? '0')}.
            </Text>
        </>
    );
};
export default AmountRanges;
