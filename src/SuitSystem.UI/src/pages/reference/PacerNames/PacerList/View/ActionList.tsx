import { DeleteButton } from '../../../../../components/Toolbar/Components/DeleteButton';
import { useStore } from '../../../../../app/stores/store';
import { bankruptcyPermissions } from '../../../../../components/layout/Menu/ReferenceMenu/permissions';
import { useBankruptcyReferenceStore } from '../../../../../app/stores/bankruptcyReferenceStore/store';
import { IPacer } from '../../interfaces';

const ActionList = ({ pacer }: { pacer: IPacer }) => {
    const { userStore } = useStore();
    const { pacerNameStore } = useBankruptcyReferenceStore();
    const editPermissions = bankruptcyPermissions(
        userStore.effectivePermissions
    );

    return (
        <>
            {editPermissions && (
                <DeleteButton
                    onClick={() =>
                        pacerNameStore.deletePacer({
                            ids: [pacer.id]
                        })
                    }
                    type="menu"
                    subtitle={`Are you sure you want to delete pacer name ${pacer.correctedName}?`}
                />
            )}
        </>
    );
};
export default ActionList;
