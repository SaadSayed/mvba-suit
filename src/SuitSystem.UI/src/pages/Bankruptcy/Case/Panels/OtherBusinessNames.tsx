import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { use } from 'chai';
import { useEffect, useState } from 'react';
import { useParams } from "react-router-dom";
import { IDebtorOtherBusinessNames } from '../../DebtorOtherBusinessNames/interfaces';
import { DisplayText } from '../../../../components/CasePanel/DisplayText';

const DBA = ({ dba }: {dba: string[]}) => {
    return (
        <>
            {dba.map((name, index) => (
                <DisplayText key={index} label={`DBA`} text={name} />
            ))}
        </>
    );
}

const FDBA = ({ fDBA }: {fDBA: string[]}) => {
    return (
        <>
            {fDBA.map((name, index) => (
                <DisplayText key={index} label={`FDBA`} text={name} />
            ))}
        </>
    );
}

const OtherBusinessNames = () => {
    const { debtorsOtherBusinessNamesStore } = useBankruptcyCaseStore();
    const [names, setNames] = useState<IDebtorOtherBusinessNames | undefined>();
    const { id } = useParams<{ id: string }>();
    useEffect(() => {
        if (id) {
            const fetch = async () => {
                const businessNames =
                    await debtorsOtherBusinessNamesStore.getDebtorOtherBusinessNames(
                        id
                    );

                if (businessNames) {
                    setNames(businessNames);
                }
            };
            fetch();
        }
    }, [id]);
    if (!names) return <></>;
    return (
        <>
            <DBA dba={names?.dBAs} />
            <FDBA fDBA={names?.fDBAs} />
        </>
    );
};
export default observer(OtherBusinessNames);
