import Debug from 'debug';
import { observer } from 'mobx-react-lite';
import { useNavigate } from "react-router-dom";
import { useStore } from '../../../../../app/stores/store';
import { IHoldEditForm } from '../Edit/interfaces';
import Page from './Page';
import AdminReference, {
    ADMIN_REFERENCE_TITLE
} from '../../AdminMenu/AdminReference';
import { HoldsRoutePath } from '../routes';
import { useSuitReferenceStore } from '../../../../../app/stores/suitReferenceStore/store';
const log = Debug('pages:reference:holds:Mew');

const New = () => {
    const { layoutStore } = useStore();
    const { holdsStore } = useSuitReferenceStore();
    const { createHold, loading } = holdsStore;
    const navigate = useNavigate();

    const onSubmit = async (data: IHoldEditForm) => {
        const updatedHold = await createHold(data);
        if (updatedHold) {
            log('create hold: ', updatedHold);
            navigate(`${HoldsRoutePath.Holds}/${updatedHold.id}`);
        }
    };

    return (
        <>
            <Page handleSubmit={onSubmit} loading={loading} />
        </>
    );
};
export default observer(New);
