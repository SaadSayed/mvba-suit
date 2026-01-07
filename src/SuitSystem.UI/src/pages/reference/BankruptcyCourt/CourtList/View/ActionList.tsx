import { DeleteButton } from '../../../../../components/Toolbar/Components/DeleteButton';
import { useStore } from '../../../../../app/stores/store';
import { bankruptcyPermissions } from '../../../../../components/layout/Menu/ReferenceMenu/permissions';
import { useBankruptcyReferenceStore } from '../../../../../app/stores/bankruptcyReferenceStore/store';
import { IBankruptcyCourt } from '../../interfaces';

const ActionList = ({ court }: { court: IBankruptcyCourt }) => {
    const { userStore } = useStore();
    const { bankruptcyCourtStore } = useBankruptcyReferenceStore();
    const editPermissions = bankruptcyPermissions(
        userStore.effectivePermissions
    );

    return (
        <>
            {editPermissions && (
                <DeleteButton
                    onClick={() =>
                        bankruptcyCourtStore.deleteCourt({ ids: [court.id] })
                    }
                    type="menu"
                    subtitle={`Are you sure you want to delete ${court?.state.label} - ${court.city}?`}
                />
            )}
        </>
    );
};
export default ActionList;
