import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { MenuItem, Link } from '@fluentui/react-components';
import { BuildingPeopleIcon } from '../../../../components/icons';
import { observer } from 'mobx-react-lite';
import { useEffect } from 'react';
import React from 'react';
import { useParams } from 'react-router-dom';
import { IBankruptcyClaimant } from '../../Claimant/interfaces';
import { formatSummary } from '../../Claimant/List/formatSummary';
import { createTractInfo } from './TractAccount';

function createSummaries(claimant: IBankruptcyClaimant) {
    const list = [];
    for (let i = 0; i < claimant?.summaries.length; i++) {
        if (claimant?.summaries[i]?.label) {
            const summary = formatSummary(claimant?.summaries[i]);
            list.push(
                `${claimant.summaries[i].label} -${summary}`
            );
        }
    }
    return list;
}

const ProofOfClaim = () => {
    const { id } = useParams<{ id: string }>();
    const { caseDetailsStore, claimantStore, tractStore } = useBankruptcyCaseStore();
    const [subject, setSubject] = React.useState<string>('');
    const [body, setBody] = React.useState<string>('');

    useEffect(() => {
        if (caseDetailsStore.loading || claimantStore.loading) return;
        const load = async () => {
            if (!id) return;
            const [bankruptcyCase] = await Promise.all([
                caseDetailsStore.getCase(id)
            ]);
            if (!bankruptcyCase) return;
            const caseNumber = bankruptcyCase.caseNumber;
            const claimInfos = claimantStore.claimantList
                .map((c) => `${createSummaries(c).join('\n')}\n\n`)
                .join('\n');

            setSubject(`${caseNumber} - ${createTractInfo(tractStore.tractList[0])}`);
            setBody(`Case Number: ${caseNumber}\n\nClaims:\n\n ${claimInfos}`);
        };

        load();
    }, [caseDetailsStore.loading, claimantStore.loading, tractStore.loading, id]);

    return (
        <>
            <MenuItem icon={<BuildingPeopleIcon />}>
                <Link
                    href={`mailto:?subject=${encodeURIComponent(subject)}&body=${encodeURIComponent(body)}`}
                >
                    Proof of Claim
                </Link>
            </MenuItem>
        </>
    );
};
export default observer(ProofOfClaim);
