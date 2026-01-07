import { IWorkOrderEvent } from '../../../interface';
import { Text } from '../../../../../../../components/typography/Text';

interface IOwnProps {
    workOrderEvent: IWorkOrderEvent;
}

const IncludeHolds = ({ workOrderEvent }: IOwnProps) => {
    return (
        <>
            <Text>
                {workOrderEvent.holds.length > 0
                    ? workOrderEvent.holds.join(', ')
                    : ''}
            </Text>
        </>
    );
};
export default IncludeHolds;
