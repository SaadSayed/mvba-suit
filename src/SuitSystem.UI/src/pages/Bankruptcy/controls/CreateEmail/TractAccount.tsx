import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { MenuItem, Link } from '@fluentui/react-components';
import { RealEstateIcon } from '../../../../components/icons';
import { observer } from 'mobx-react-lite';
import { useEffect } from 'react';
import React from 'react';
import { printListOptions } from '../../../../app/utilities/listOption/printListOptions';
import { IBankruptcyTract } from '../../Tract/interfaces';
import { useParams } from 'react-router-dom';

export function createTractInfo(tract: IBankruptcyTract) {
    return `${tract.assessedName} - ${printListOptions(tract.jurisdictions)} ${tract.accountNumber}`;
}

const TractAccount = () => {
    const { id } = useParams<{ id: string }>();
    const { caseDetailsStore, tractStore } = useBankruptcyCaseStore();
    const [subject, setSubject] = React.useState<string>('');
    const [body, setBody] = React.useState<string>('');

    useEffect(() => {
        if (caseDetailsStore.loading || tractStore.loading) return;
        const load = async () => {
            if (!id) return;
            const [bankruptcyCase] = await Promise.all([
                caseDetailsStore.getCase(id)
            ]);
            if (!bankruptcyCase) return;
            const caseNumber = bankruptcyCase.caseNumber;
            const tractInfos = tractStore.tractList
                .map((t) => createTractInfo(t))
                .join('\n');

            setSubject(
                `${caseNumber} - ${createTractInfo(tractStore.tractList[0])}`
            );
            setBody(
                `Case Number: ${caseNumber}\n\nTract Information:\n${tractInfos}`
            );
        };

        load();
    }, [caseDetailsStore.loading, tractStore.loading, id]);

    return (
        <>
            <MenuItem icon={<RealEstateIcon />}>
                <Link
                    href={`mailto:?subject=${encodeURIComponent(subject)}&body=${encodeURIComponent(body)}`}
                >
                    Tract | Account Info.{' '}
                </Link>
            </MenuItem>
        </>
    );
};
export default observer(TractAccount);
