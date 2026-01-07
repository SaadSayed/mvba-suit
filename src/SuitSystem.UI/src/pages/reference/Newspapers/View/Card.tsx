import { INewspaper } from '../INewspaper';
import ViewCard from '../../../../components/ViewCard';
import {
    DisplayText,
    DisplayAddress,
    DisplayPhone,
    DisplayEmail,
    DisplayTextArea
} from '../../../../components/CasePanel';
import { userPermissionStorage } from '../../../../app/stores/storage/storage';
import ActionList from '../ActionList';

const Card = ({
    newspaper,
    onSelect,
    isSelected,
    truncate = false,
    truncateLength = 80
}: {
    newspaper?: INewspaper;
    onSelect?: (id: string) => void;
    isSelected?: boolean;
    truncate?: boolean;
    truncateLength?: number;
}) => {
    if (!newspaper) return <></>;
    const isAdmin = userPermissionStorage.get()?.isAdmin 
    return (
        <>
            <ViewCard
                title={newspaper?.name ?? ''}
                description={
                    newspaper?.county?.label
                        ? `${newspaper?.county.label} County`
                        : ''
                }
                route={`/newspapers/${newspaper?.id}`}
                onSelectionChange={
                    onSelect ? () => onSelect(newspaper?.id) : undefined
                }
                isSelected={isSelected}
                style={{
                    minWidth: '380px',
                    width: '380px'

                }}
                actionList={
                    <ActionList newspaper={newspaper} />
                }
            >
                <DisplayText
                    text={newspaper?.publicationDay}
                    label="Publication Day"
                />
                <DisplayText
                    text={newspaper?.contactName}
                    label="Contact Person"
                />
             
                <DisplayAddress address={newspaper?.address} />
                <DisplayPhone phone={newspaper?.phone} />
                <DisplayPhone phone={newspaper?.fax} label="Fax" />
                <DisplayEmail email={newspaper?.email} label="Email" />
              
                <DisplayTextArea
                    text={newspaper?.comment}
                    label="Comments"
                    truncate={truncate}
                    truncateLength={truncateLength}
                />
            </ViewCard>
        </>
    );
};
export default Card;
