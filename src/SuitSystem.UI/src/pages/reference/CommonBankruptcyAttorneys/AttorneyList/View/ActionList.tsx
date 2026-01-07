import { MenuItem } from '@fluentui/react-components';
import { ICommonBankruptcyAttorney } from '../../interface';
import { DeleteButton } from '../../../../../components/Toolbar/Components/DeleteButton';
import { useStore } from '../../../../../app/stores/store';
import { DownloadIcon } from '../../../../../components/icons';
import { bankruptcyPermissions } from '../../../../../components/layout/Menu/ReferenceMenu/permissions';
import { useBankruptcyReferenceStore } from '../../../../../app/stores/bankruptcyReferenceStore/store';

const ActionList = ({ attorney }: { attorney: ICommonBankruptcyAttorney }) => {
    const { userStore } = useStore();
    const { commonBankruptcyAttorneyStore } = useBankruptcyReferenceStore();
    const editPermissions = bankruptcyPermissions(
        userStore.effectivePermissions
    );

    return (
        <>
            {editPermissions && (
                <DeleteButton
                    onClick={() =>
                        commonBankruptcyAttorneyStore.deleteAttorney({
                            ids: [attorney.id]
                        })
                    }
                    type="menu"
                    subtitle={`Are you sure you want to delete ${attorney?.name}?`}
                />
            )}

            <MenuItem
                onClick={() =>
                    commonBankruptcyAttorneyStore.downloadLabels([attorney.id])
                }
                icon={<DownloadIcon />}
            >
                Download Labels
            </MenuItem>
        </>
    );
};
export default ActionList;
