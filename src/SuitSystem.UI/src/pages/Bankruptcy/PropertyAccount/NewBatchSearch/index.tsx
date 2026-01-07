import { useParams } from "react-router-dom";
import { useEffect } from 'react';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { observer } from 'mobx-react-lite';
import BankruptcyTitle from '../../controls/BankruptcyTitle';
import { CommonActionButtons } from '../../controls/CommonActionButtons';
import List from '../../Tract/BatchAccountList/List';

const BatchAccountList = () => {
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    const { tractStore, propertyAccountStore } = useBankruptcyCaseStore();

    useEffect(() => {
        if (id && id2) {
            const fetchAccounts = async () => {
                await Promise.all([
                    tractStore.loadTracts(id),
                    propertyAccountStore.loadAccounts(id2)
                ]);
            };
            fetchAccounts();
        }
    }, [id, id2]);

    return (
        <>
            <BankruptcyTitle action={<CommonActionButtons />} />
            <List  tractOrPropertyAccount='propertyAccount'/>
        </>
    );
};
export default observer(BatchAccountList);
