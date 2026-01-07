import { IClerk } from '../../../../app/interfaces/IClerk';
import Spinner from '../../../../components/Spinner';
import { DisplayAddress } from '../../../../components/CasePanel/DisplayAddress';
import Card from '../../../../components/ViewCard';
import { DisplayPhone } from '../../../../components/CasePanel/DisplayPhone';
import { createClerkTitle } from '../utils';
import { userPermissionStorage } from '../../../../app/stores/storage/storage';
import ActionList from './ActionList';

const ViewCard = ({
    clerk,
    onSelect,
    isSelected
}: {
    clerk?: IClerk;
    onSelect?: (id: string) => void;
    isSelected?: boolean;
}) => {
    
    if (!clerk) return <Spinner />;
    const title = createClerkTitle(clerk);
    return (
        <Card 
            title={title}
            style={{
                minWidth: '380px',
                width: '380px',
            }}
            route={`/clerks/${clerk?.id}`}
            description={clerk?.name}
            onSelectionChange={onSelect ? () => onSelect(clerk?.id) : undefined}
            isSelected={isSelected}
            actionList={<ActionList 
                clerk={clerk} />}
        >
            <DisplayAddress address={clerk?.address} />
            <DisplayPhone phone={clerk?.phone} />
            <DisplayPhone phone={clerk?.fax} label="Fax" />
            <br />
        </Card>
    );
};
export default ViewCard;
