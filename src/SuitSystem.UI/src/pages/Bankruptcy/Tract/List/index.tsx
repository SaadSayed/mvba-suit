import { useParams } from "react-router-dom";
import { useEffect } from 'react';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import List from './List';
import { observer } from 'mobx-react-lite';

// Route: bankruptcy/145701560/tracts
const TractList = () => {
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    const { propertyAccountStore } = useBankruptcyCaseStore();

    useEffect(() => {
        if (id2) {
            propertyAccountStore.loadAccounts(id2);
        }
    }, [id, id2]);

    return (
        <>
            <List />
        </>
    );
};
export default observer(TractList);
