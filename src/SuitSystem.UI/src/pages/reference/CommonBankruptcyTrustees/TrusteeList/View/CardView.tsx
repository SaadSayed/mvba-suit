import Spinner from "../../../../../components/Spinner";
import Card from '../../../../../components/ViewCard';
import { CommonBankruptcyTrusteePath } from "../../routes";
import { DisplayAddress, DisplayEmail, DisplayPhone } from "../../../../../components/CasePanel";
import ActionList from "./ActionList";
import { ICommonBankruptcyTrustee } from "../../interfaces";

const ViewCard = ({
    trustee,
    onSelect,
    isSelected
}: {
    trustee?: ICommonBankruptcyTrustee;
    onSelect?: (id: string) => void;
    isSelected?: boolean;
}) => {
    
    if (!trustee) return <Spinner />;
    return (
        <Card 
            title={trustee?.name}
            style={{
                minWidth: '380px',
                width: '380px',
            }}
            route={`${CommonBankruptcyTrusteePath.List}/${trustee?.id}`}
            onSelectionChange={onSelect ? () => onSelect(trustee?.id) : undefined}
            isSelected={isSelected}
            actionList={<ActionList trustee={trustee} />
            }
        >
            <DisplayAddress address={trustee?.address} />
            <DisplayEmail email={trustee?.email} />
            <DisplayPhone phone={trustee?.phone} />
            <DisplayPhone phone={trustee?.fax} label="Fax" />
        </Card>
    );
};
export default ViewCard;
