import {
    DisplayAddress,
    DisplayEmail,
    DisplayPhone,
    DisplayText
} from '../../../../components/CasePanel';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { useEffect, useState } from 'react';
import { IBankruptcyAttorney } from '../../Attorney/interfaces';
import { observer } from 'mobx-react-lite';

const ExpandedList = ({ attorneys }: { attorneys: IBankruptcyAttorney[] }) => {
    if (attorneys.length === 0) return <></>;
    return (
        <>
            {attorneys.map((attorney) => (
                <>
                    <DisplayText label="" text={'Attorney'} bold />
                    <DisplayText
                        text={attorney?.name}
                        label=""
                        bold
                        to={`/bankruptcy/${attorney.bankruptcyCaseId}/attorneys/${attorney.id}`}
                    />
                    <DisplayAddress address={attorney.address} /><br />
                    <DisplayEmail email={attorney.email} />
                    <DisplayPhone phone={attorney.phone} />
                    <br />
                </>
            ))}
        </>
    );
};

const AttorneyList = ({ attorneys }: { attorneys: IBankruptcyAttorney[] }) => {
    if (attorneys.length === 0) return <></>;

    return (
        <>
            <ExpandedList attorneys={attorneys} />
        </>
    );
};

const ViewAttorneyCard = ({ attorneyIds}: { attorneyIds: string[] }) => {
    const { attorneyStore } = useBankruptcyCaseStore();
    const [linkedAttorneys, setLinkedAttorneys] = useState<
        IBankruptcyAttorney[]
    >([]);
    useEffect(() => {
        if (attorneyIds && attorneyIds.length > 0) {
            const fetchParticipant = async () => {
                const list =
                    await attorneyStore.getAttorneyListByIds(attorneyIds);
                if (list) {
                    setLinkedAttorneys(list);
                }
            };
            fetchParticipant();
        }
    }, [attorneyIds]);

    // We only want to print the attorneys on the main bankruptcy case page
    if (linkedAttorneys.length === 0) return <></>;
    return (
        <>
            <AttorneyList attorneys={linkedAttorneys} />
        </>
    );
};
export default observer(ViewAttorneyCard);
