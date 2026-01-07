import { useEffect } from 'react';
import { useParams } from "react-router-dom";
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import List from './List';
import Debug from 'debug';
const debug = Debug('Bankruptcy:History');

const CaseHistoryList = () => {
    const { id } = useParams<{ id: string }>();
    const { bankruptcyCaseHistoryStore } = useBankruptcyCaseStore();

    useEffect(() => {
        if (id) {
            debug('Loading case history for case', id);
            const fetchCaseHistory = async () => {
                await bankruptcyCaseHistoryStore.loadHistory(id);
            };
            fetchCaseHistory();
        }
    }, [id]);

    return (
        <>
            <List />
        </>
    );
};
export default CaseHistoryList;
