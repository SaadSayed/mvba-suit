import Card from '../../../../../../components/ViewCard';
import { DisplayText } from '../../../../../../components/CasePanel';
import { IBankruptcyClaim } from '../../../interfaces';
import Spinner from '../../../../../../components/Spinner';
import { DisplayDate } from '../../../../../../components/CasePanel/DisplayDate';
import { formatAsCurrency } from '../../../../../../app/utilities/text/formatAsCurrency';

const ViewCard = ({
    claim,
    onSelect,
    isSelected
}: {
    claim?: IBankruptcyClaim;
    onSelect?: (id: string) => void;
    isSelected?: boolean;
}) => {
    if (!claim) return <Spinner />;
    return (
        <Card
            title={claim?.event?.document?.label ?? 'Event'}
            style={{
                minHeight: '200px',
                minWidth: '300px'
            }}
            description={''}
            onSelectionChange={onSelect ? () => onSelect(claim?.id) : undefined}
            isSelected={isSelected}
        >
            <DisplayText
                label="Property Account"
                text={claim?.bankruptcyPropertyAccount?.label ?? ''}
            />
            <DisplayDate label="Event Date" date={claim?.event?.eventDate} />
            <DisplayText label="Base Tax" text={formatAsCurrency(claim?.baseTax)} />
            <DisplayText label="Total Due" text={formatAsCurrency(claim?.totalDue)} />
            <DisplayText label="Years Due" text={claim?.yearsDue} />
            <DisplayText label="Estimated Years" text={claim?.estimatedYears} />
            <br />
        </Card>
    );
};
export default ViewCard;
