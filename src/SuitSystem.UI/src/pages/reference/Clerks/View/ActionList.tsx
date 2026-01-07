import { MenuItem } from '@fluentui/react-components';
import { IClerk } from '../../../../app/interfaces/IClerk';
import { useStore } from '../../../../app/stores/store';
import { DeleteButton } from '../../../../components/Toolbar/Components/DeleteButton';
import { userHasReferencePageEditPermission } from '../../userPermissions';
import { createClerkTitle } from '../utils';
import { DownloadIcon } from '../../../../components/icons';
import { useSuitReferenceStore } from '../../../../app/stores/suitReferenceStore/store';

const ActionList = ({ clerk}: { clerk: IClerk}) => {
    const { userStore } = useStore();
    const { clerkStore } = useSuitReferenceStore();
    const editPermissions = userHasReferencePageEditPermission(
        userStore.effectivePermissions
    );
    const clerkTitle = createClerkTitle(clerk);
    return (
        <>
            {editPermissions && (
                <DeleteButton
                    onClick={() => clerkStore.deleteClerk(clerk.id)}
                    type="menu"
                    subtitle={`Are you sure you want to delete ${clerkTitle}?`}
                />
            )}

            <MenuItem
                onClick={() => clerkStore.downloadPrintLabels([clerk.id])}
                icon={<DownloadIcon />}
            >
                Download Labels
            </MenuItem>
        </>
    );
};
export default ActionList;
