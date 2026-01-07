import { MenuItem } from '@fluentui/react-components';
import { DeleteButton } from '../../../../../components/Toolbar/Components/DeleteButton';
import { useStore } from '../../../../../app/stores/store';
import { DownloadIcon } from '../../../../../components/icons';
import { bankruptcyPermissions } from '../../../../../components/layout/Menu/ReferenceMenu/permissions';
import { ICommonBankruptcyTrustee } from '../../interfaces';
import { useBankruptcyReferenceStore } from '../../../../../app/stores/bankruptcyReferenceStore/store';

const ActionList = ({ trustee }: { trustee: ICommonBankruptcyTrustee }) => {
    const { userStore } = useStore();
    const { commonBankruptcyTrusteeStore } = useBankruptcyReferenceStore();
    const editPermissions = bankruptcyPermissions(
        userStore.effectivePermissions
    );

    return (
        <>
            {editPermissions && (
                <DeleteButton
                    onClick={() =>
                        commonBankruptcyTrusteeStore.deleteTrustee({
                            ids: [trustee.id]
                        })
                    }
                    type="menu"
                    subtitle={`Are you sure you want to delete ${trustee?.name}?`}
                />
            )}

            <MenuItem
                onClick={() =>
                    commonBankruptcyTrusteeStore.downloadLabels([trustee.id])
                }
                icon={<DownloadIcon />}
            >
                Download Labels
            </MenuItem>
        </>
    );
};
export default ActionList;
