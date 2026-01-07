import Spinner from '../../../../../components/Spinner';
import { IClaimAgent } from '../../interfaces';
import Card from '../../../../../components/ViewCard';
import { ClaimAgentsPath } from '../../routes';
import ActionList from './ActionList';
import {
    DisplayAddress,
    DisplayPhone,
    DisplaySubtitle,
    DisplayURL
} from '../../../../../components/CasePanel';

const hasValidAddress = (item: any): boolean => {
    return item?.street && item?.city && item?.zipCode;
};

const ClaimAgentCard = ({
    agent,
    onSelect,
    isSelected
}: {
    agent?: IClaimAgent;
    onSelect?: (id: string) => void;
    isSelected?: boolean;
}) => {
    if (!agent) return <Spinner />;

    const showShippingAddress = hasValidAddress({
        street: agent?.shippingAddress?.street,
        city: agent?.shippingAddress?.city,
        zipCode: agent?.shippingAddress?.zipCode
    });

    const showMailingAddress = hasValidAddress({
        street: agent?.mailingAddress?.street,
        city: agent?.mailingAddress?.city,
        zipCode: agent?.mailingAddress?.zipCode
    });

    return (
        <Card
            title={agent?.agentName}
            style={{
                minWidth: '440px',
                width: '440px'
            }}
            route={`${ClaimAgentsPath.List}/${agent?.id}`}
            description={''}
            onSelectionChange={onSelect ? () => onSelect(agent?.id) : undefined}
            isSelected={isSelected}
            actionList={<ActionList claimAgent={agent} />}
        >
            {showMailingAddress ? (
                <>
                    <DisplaySubtitle text="Mailing Address" />
                
                    <DisplayAddress address={agent?.mailingAddress} />
                
                </>
            ) : (
                <></>
            )}
            {showShippingAddress ? (
                <>
                    <DisplaySubtitle text="Shipping Address" />
                    <DisplayAddress address={agent?.shippingAddress} />
                </>
            ) : (
                <> </>
            )}

            <DisplayPhone phone={agent?.phone} />
            <DisplayURL url={agent?.website} />
            <br />
        </Card>
    );
};
export default ClaimAgentCard;
