import { MenuItem } from '@fluentui/react-components';

import { DeleteButton } from '../../../../../components/Toolbar/Components/DeleteButton';
import { useStore } from '../../../../../app/stores/store';
import { DownloadIcon } from '../../../../../components/icons';
import { bankruptcyPermissions } from '../../../../../components/layout/Menu/ReferenceMenu/permissions';
import { useBankruptcyReferenceStore } from '../../../../../app/stores/bankruptcyReferenceStore/store';
import { IClaimAgent } from '../../interfaces';

const ActionList = ({ claimAgent }: { claimAgent: IClaimAgent }) => {
    const { userStore } = useStore();
    const { claimAgentStore } = useBankruptcyReferenceStore();
    const editPermissions = bankruptcyPermissions(
        userStore.effectivePermissions
    );

    return (
        <>
            {editPermissions && (
                <DeleteButton
                    onClick={() =>
                        claimAgentStore.deleteClaimAgent({
                            ids: [claimAgent.id]
                        })
                    }
                    type="menu"
                    subtitle={`Are you sure you want to delete ${claimAgent?.agentName}?`}
                />
            )}

            <MenuItem
                onClick={() => claimAgentStore.downloadLabels([claimAgent.id])}
                icon={<DownloadIcon />}
            >
                Download Labels
            </MenuItem>
        </>
    );
};
export default ActionList;
