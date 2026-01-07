import Spinner from '../../../../../components/Spinner';
import { ICommonBankruptcyAttorney } from '../../interface';
import Card from '../../../../../components/ViewCard';
import { CommonBankruptcyAttorneyPath } from '../../routes';
import { DisplayAddress, DisplayEmail, DisplayPhone } from '../../../../../components/CasePanel';
import ActionList from './ActionList';

const ViewCard = ({
    attorney,
    onSelect,
    isSelected
}: {
    attorney?: ICommonBankruptcyAttorney;
    onSelect?: (id: string) => void;
    isSelected?: boolean;
}) => {
    if (!attorney) return <Spinner />;
    return (
        <Card
            title={attorney?.name}
            style={{
                minWidth: '380px',
                width: '380px',
            }}
            route={`${CommonBankruptcyAttorneyPath.List}/${attorney?.id}`}
            description={attorney?.firmName}
            onSelectionChange={
                onSelect ? () => onSelect(attorney?.id) : undefined
            }
            isSelected={isSelected}
            actionList={<ActionList attorney={attorney} />}
        >
            <DisplayAddress address={attorney?.address} />
            <DisplayEmail email={attorney?.email} />
            <DisplayPhone phone={attorney?.phone} />
            <DisplayPhone phone={attorney?.fax} label="Fax" />
       
        </Card>
    );
};
export default ViewCard;
