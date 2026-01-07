import { useParams } from "react-router-dom";
import { useStore } from '../../../../app/stores/store';
import { useEffect } from 'react';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import List from './List';


const PropertyAccountsList = () => {
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    const { propertyAccountStore } = useBankruptcyCaseStore();
    const { commentStore } = useStore();
    useEffect(() => {
        if (id && id2) {
            const fetchAccounts = async () => {
                await Promise.all([
                    propertyAccountStore.loadAccounts(id2),
                    commentStore.loadComments(id)
                ]);
            };
            fetchAccounts();
        }
    }, [id]);
    return (
        <>
            <List />
        </>
    );
};
export default PropertyAccountsList;
