import Spinner from '../../../../components/Spinner';
import Card from '../../../../components/ViewCard';
import { DisplayText } from '../../../../components/CasePanel';
import { IBankruptcyClaimant } from '../interfaces';
import { formatSummary } from './formatSummary';
import { ICommentConfig } from '../../../../components/layout/SideNav/PageWithPanelScroll';
import AlertPanel from '../../../../components/layout/Comment/AlertPanel';

const CreateSummaries = (claimant: IBankruptcyClaimant) => {
    const list = [];
    for (let i = 0; i < claimant?.summaries.length; i++) {
        if (claimant?.summaries[i]?.label) {
            const summary = formatSummary(claimant?.summaries[i]);
            list.push(
                <DisplayText
                    key={i}
                    label={claimant.summaries[i].label}
                    text={summary}
                />
            );
        }
    }
    return list;
};

const ViewCard = ({
    claimant,
    onSelect,
    isSelected
}: {
    claimant?: IBankruptcyClaimant;
    onSelect?: (id: string) => void;
    isSelected?: boolean;
}) => {
    if (!claimant) return <Spinner />;
    const commentConfig: ICommentConfig = {
        path: `/bankruptcy/${claimant.bankruptcyCaseId}/claimants/${claimant.id}`
    };
    return (
        <Card
            title={claimant?.jurisdiction.label}
            style={{
                minWidth: '500px',
                width: '500px'
            }}
            route={`/bankruptcy/${claimant.bankruptcyCaseId}/claimants/${claimant?.id}`}
            description={''}
            onSelectionChange={
                onSelect ? () => onSelect(claimant?.id) : undefined
            }
            isSelected={isSelected}
        >
            <DisplayText label="" text={claimant.clientNoticeStatus.label === "Unknown" ? "" : claimant.clientNoticeStatus.label} />
            {CreateSummaries(claimant)}
            <br />
            <AlertPanel commentConfig={commentConfig} />
        </Card>
    );
};
export default ViewCard;
