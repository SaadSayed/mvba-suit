import Spinner from '../../../../components/Spinner';
import { Text } from '@fluentui/react-components';
import {
    DisplayAddress,
    DisplayEmail,
    DisplayPhone,
    DisplayText
} from '../../../../components/CasePanel';
import { IBankruptcyParticipant } from '../interfaces';
import { observer } from 'mobx-react-lite';
import { useLocation } from 'react-router-dom';
import AttorneyCard from './AttorneyCard';
import DoubleColumn from '../../../../components/layout/DoubleColumn';
import { cardTextStyles } from '../../../../components/ViewCard';
import { useStore } from '../../../../app/stores/store';
import { DeleteButton } from '../../../../components/Toolbar/Components/DeleteButton';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { ICommentConfig } from '../../../../components/layout/SideNav/PageWithPanelScroll';
import AlertPanel from '../../../../components/layout/Comment/AlertPanel';
import CommonViewCard from '../../../../components/ViewCard';
import DisplayList from '../../../../components/CasePanel/DisplayList';
import ProSe from './ProSe';

const List = ({
    label,
    listItem,
    size = 10,
    truncate = false
}: {
    label: string;
    listItem: string[];
    size: number;
    truncate: boolean;
}) => {
    return (
        <DisplayList
            list={listItem}
            label={label}
            options={{ size, truncate }}
        />
    );
};

const ViewCard = ({
    participant,
    onSelect,
    isSelected
}: {
    participant?: IBankruptcyParticipant;
    onSelect?: (id: string) => void;
    isSelected?: boolean;
}) => {
    const location = useLocation();
    const { layoutStore } = useStore();
    const { participantStore } = useBankruptcyCaseStore();
    const styles = cardTextStyles();
    if (!participant) return <Spinner />;

    const isCasePage = !location.pathname.includes('participant');
    const targetCasePanelWidth = Math.min(
        layoutStore.contentDimensions.width - 296,
        1200
    );
    const commentConfig: ICommentConfig = {
        path: `/bankruptcy/${participant.bankruptcyCaseId}/participants/${participant.id}`
    };

    if (!isCasePage) {
        return (
            <>
                <CommonViewCard
                    description={participant?.participantType.label}
                    title={`${participant?.name} ${participant?.isProSe ? '(Pro Se)' : ''}`}
                    route={`/bankruptcy/${participant.bankruptcyCaseId}/participants/${participant?.id}`}
                    isSelected={isSelected}
                    style={{
                        width: isCasePage ? targetCasePanelWidth : '380px',
                        minWidth: isCasePage ? targetCasePanelWidth : '380px',
                        maxWidth: isCasePage ? targetCasePanelWidth : '380px'
                    }}
                    onSelectionChange={
                        onSelect ? () => onSelect(participant?.id) : undefined
                    }
                    actionList={
                        participantStore.data.canEdit ? (
                            <DeleteButton
                                onClick={() =>
                                    participantStore.deleteParticipant({
                                        ids: [participant.id]
                                    })
                                }
                                type="menu"
                                subtitle={`Are you sure you want to delete ${participant?.name}?`}
                            />
                        ) : undefined
                    }
                >
                    <DisplayAddress address={participant?.address} />
                    {participant?.corporateTaxId && (
                        <>
                            <DisplayText
                                text={participant?.corporateTaxId}
                                label="Corporate Tax ID"
                            />
                        </>
                    )}

                    {participant?.ssn && (
                        <>
                            <DisplayText text={participant?.ssn} label="SSN" />
                        </>
                    )}

                    <DisplayPhone phone={participant?.phone} />
                    <DisplayEmail email={participant?.email} />

                    <DisplayText
                        text={participant?.serviceType?.label}
                        label="Service Type"
                    />

                    {participant?.akas && participant.akas.length > 0 && (
                        <List
                            label={'AKA'}
                            listItem={participant?.akas}
                            size={3}
                            truncate={true}
                        />
                    )}
                    {participant?.fkas && participant.fkas.length > 0 && (
                        <>
                            <List
                                label={'FKA'}
                                listItem={participant?.fkas}
                                size={10}
                                truncate={false}
                            />
                        </>
                    )}

                    <br />
                    <AlertPanel commentConfig={commentConfig} />
                </CommonViewCard>
            </>
        );
    }
    return (
        <div
            style={{
                width: isCasePage ? targetCasePanelWidth : '380px',
                minWidth: isCasePage ? targetCasePanelWidth : '380px',
                maxWidth: isCasePage ? targetCasePanelWidth : '380px'
            }}
        >
            <DoubleColumn
                left={
                    <>
                        <DisplayText
                            className={styles.text}
                            label=""
                            text={participant?.participantType.label}
                            bold
                        />
                        <DisplayText
                            label=""
                            text={`${participant?.name} ${participant?.isProSe ? '(Pro Se)' : ''}`}
                            bold
                            to={`/bankruptcy/${participant.bankruptcyCaseId}/participants/${participant?.id}`}
                        />
                        <DisplayAddress address={participant?.address} />
                        {participant?.corporateTaxId && (
                            <>
                                <DisplayText
                                    text={participant?.corporateTaxId}
                                    label="Corporate Tax ID"
                                />
                            </>
                        )}
                        {participant?.ssn && (
                            <>
                                <DisplayText
                                    text={participant?.ssn}
                                    label="SSN"
                                />
                            </>
                        )}

                        <DisplayPhone phone={participant?.phone} />
                        <DisplayEmail email={participant?.email} />
                        {participant?.akas && participant.akas.length > 0 && (
                            <>
                                <List
                                    label={'AKA'}
                                    listItem={participant?.akas}
                                    size={10}
                                    truncate={false}
                                />
                            </>
                        )}
                        {participant?.fkas && participant.fkas.length > 0 && (
                            <>
                                <List
                                    label={'FKA'}
                                    listItem={participant?.fkas}
                                    size={10}
                                    truncate={false}
                                />
                            </>
                        )}
                        <br />
                        <AlertPanel commentConfig={commentConfig} />
                    </>
                }
                right={
                    <>
                        <ProSe debtor={participant} />
                        {participant.isProSe ? (
                            <></>
                        ) : (
                            <AttorneyCard
                                attorneyIds={participant.linkedAttorneys}
                            />
                        )}
                    </>
                }
            />
          
            <div style={{ height: '18px' }} />
        </div>
    );
};
export default observer(ViewCard);
