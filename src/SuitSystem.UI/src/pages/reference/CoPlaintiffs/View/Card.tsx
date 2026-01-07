
import { ICoPlaintiffListItem } from '../../../../app/interfaces/ICoPlaintiff';
import { printListOptions } from '../../../../app/utilities/listOption/printListOptions';
import { DisplayAddress, DisplayText, DisplayTextArea } from '../../../../components/CasePanel';
import ViewCard from '../../../../components/ViewCard';
import ActionList from '../ActionList';
import { CoPlaintiffRoutePath } from '../routes';

const Card = ({
    coPlaintiff,
    onSelect,
    isSelected,
    truncate = false,
    truncateLength = 50
}: {
    coPlaintiff?: ICoPlaintiffListItem;
    onSelect?: (id: string) => void;
    isSelected?: boolean;
    truncate?: boolean;
    truncateLength?: number;
}) => {
    if (!coPlaintiff) return <></>;
    const list = coPlaintiff.counties.length > 0 ? printListOptions(coPlaintiff.counties) : '';
    return (
        <>
            <ViewCard
                title={coPlaintiff?.name ?? ''}
                description={coPlaintiff?.coPlaintiffType?.label ?? ''}
                route={`${CoPlaintiffRoutePath.ListCoPlaintiffs}/${coPlaintiff.id}`}
                onSelectionChange={
                    onSelect ? () => onSelect(coPlaintiff?.id) : undefined
                }
                isSelected={isSelected}
                style={{
                   minWidth: '380px',
                }}
                actionList={<ActionList coPlaintiff={coPlaintiff} />}
            >
                <DisplayAddress address={coPlaintiff?.address} />
                <DisplayText 
                    text={coPlaintiff?.contactPersonName}
                    label="Contact Person"
                />
               <DisplayText 
                    text={coPlaintiff?.contactPersonTitle}
                    label="Contact Title"
                />
                <DisplayTextArea 
                    text={list}
                    label=""
                    truncate
                    truncateLength={truncateLength}
                />
              
            </ViewCard>
        </>
    );
};
export default Card;
