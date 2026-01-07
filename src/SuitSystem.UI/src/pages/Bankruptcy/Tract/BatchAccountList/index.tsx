import { useParams } from "react-router-dom";
import { useEffect } from 'react';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import List from './List';
import { observer } from 'mobx-react-lite';

const BatchAccountList = () => {
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    const { tractStore } = useBankruptcyCaseStore();

    useEffect(() => {
        if (id) {
            const fetchTracts = async () => {
                await Promise.all([
                    tractStore.loadTracts(id),
                   
                ]);
            };

            fetchTracts();
        }
    }, [id]);

    return (
        <>
            <List  tractOrPropertyAccount='tract'/>
        </>
    );
};
export default observer(BatchAccountList);
