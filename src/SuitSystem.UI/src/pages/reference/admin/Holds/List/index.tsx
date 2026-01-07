import { observer } from 'mobx-react-lite';
import { useEffect } from 'react';
import { useStore } from '../../../../../app/stores/store';
import List from './List';
import AdminReference, {
    ADMIN_REFERENCE_TITLE
} from '../../AdminMenu/AdminReference';
import { useSuitReferenceStore } from '../../../../../app/stores/suitReferenceStore/store';
import Title from '../../../../../components/layout/Title';

/**
 * Setup helper used to display the HoldItemListPage.
 * @returns List Holds page
 */
const ListHolds = () => {
    const { layoutStore } = useStore();
    const { holdsStore } = useSuitReferenceStore();
    const { loadHoldList, loadingInitial, holdsRegistry } = holdsStore;

    useEffect(() => {
        if (holdsRegistry.size <= 1) loadHoldList();
    }, [holdsRegistry.size]);

    return (
        <>
            <Title title={{ text: 'Holds' }} />
            <List />
        </>
    );
};
export default observer(ListHolds);
