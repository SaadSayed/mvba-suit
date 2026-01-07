import { useWhatChanged } from '@simbathesailor/use-what-changed';
import Debug from 'debug';
import { observer } from 'mobx-react-lite';
import React, { useEffect } from 'react';
import { useParams } from 'react-router-dom';
import { useStore } from '../../../../../app/stores/store';
import { IHold } from '../../../../../app/interfaces/IHold';
import { IHoldEditForm } from './interfaces';
import Page from './Page';
import AdminReference, {
    ADMIN_REFERENCE_TITLE
} from '../../AdminMenu/AdminReference';
import { useSuitReferenceStore } from '../../../../../app/stores/suitReferenceStore/store';
import Title from '../../../../../components/layout/Title';
const log = Debug('pages:reference:holds:Edit');

const Edit = () => {
    const { layoutStore } = useStore();
    const { holdsStore } = useSuitReferenceStore();
    const { getHoldById, updateHold, loadingInitial, loading } = holdsStore;
    const { id } = useParams();

    const [hold, setHold] = React.useState<IHold | undefined>(undefined);

    const deps = [id];
    const names = 'id';
    useWhatChanged(deps, names);
    useEffect(() => {
        if (id && !loadingInitial) {
            const fetch = async () => {
                const currentHold = await getHoldById(id);
                setHold(currentHold);
            };
            fetch();
        }
    }, deps);

    const onSubmit = async (data: IHoldEditForm) => {
        if (hold) {
            const updatedHold = await updateHold(data, hold.id);

            if (updatedHold) {
                log('update hold: ', updatedHold);
                setHold(updatedHold);
            }
        }
    };

    return (
        <>
            <Title title={{ text: 'Hold' }} />
            <Page
                hold={hold}
                handleSubmit={onSubmit}
                loadingInitial={loadingInitial}
                loading={loading}
                broadcastChannel={holdsStore.broadcastChannel}
            />
        </>
    );
};
export default observer(Edit);
