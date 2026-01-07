import Spinner from "../../../../../components/Spinner";
import Card from '../../../../../components/ViewCard';
import { DisplayText } from "../../../../../components/CasePanel";
import ActionList from "./ActionList";
import { IBankruptcyCourt } from "../../interfaces";
import { BankruptcyCourtPath } from "../../routes";

const ViewCard = ({
    court,
    onSelect,
    isSelected
}: {
    court?: IBankruptcyCourt;
    onSelect?: (id: string) => void;
    isSelected?: boolean;
}) => {
    
    if (!court) return <Spinner />;
    return (
        <Card 
            title={court?.state?.label}
            style={{
                minHeight: '220px',
                minWidth: '380px',
            }}
            route={`${BankruptcyCourtPath.List}/${court?.id}`}
            description={court?.city}
            onSelectionChange={onSelect ? () => onSelect(court?.id) : undefined}
            isSelected={isSelected}
            actionList={<ActionList court={court} />} 
        >
            <DisplayText text={`District: ${court?.district}`} />
            <DisplayText text={`Division: ${court?.division}`} />
            <br />
        </Card>
    );
};
export default ViewCard;
