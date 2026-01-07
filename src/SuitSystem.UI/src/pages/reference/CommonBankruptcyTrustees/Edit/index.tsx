import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../app/stores/store';
import { bankruptcyChangeDataPermissions } from '../../../../components/layout/Menu/ReferenceMenu/permissions';
import { FormPage } from '../../../../components/FormPage';
import { ICommonBankruptcyTrustee } from '../interfaces';
import { ICommonBankruptcyTrusteeFormData } from './interfaces';
import TrusteeForm from './TrusteeForm';
import { validation } from './validation';
import { createFormDefaults } from './createFormDefaults';
import { useBankruptcyReferenceStore } from '../../../../app/stores/bankruptcyReferenceStore/store';
import Title from '../../../../components/layout/Title';

const Edit = () => {
    const { userStore } = useStore();
    const { commonBankruptcyTrusteeStore } = useBankruptcyReferenceStore();
    const editPermissions = bankruptcyChangeDataPermissions(
        userStore.effectivePermissions
    );
    commonBankruptcyTrusteeStore.setEditPermission(editPermissions);
    const {
        getTrustee,
        updateTrustee,
        createTrustee,
        deleteTrustee,
        downloadLabels,
        isDownloadingLabels
    } = commonBankruptcyTrusteeStore;
    return (
        <>
            <Title
                title={{
                    text: 'Common Trustees'
                }}
            />
            <FormPage<ICommonBankruptcyTrustee, ICommonBankruptcyTrusteeFormData>
                itemName="trustee"
                data={{
                    getItem: getTrustee,
                    create: createTrustee,
                    update: updateTrustee,
                    delete: deleteTrustee,
                    downloadPrintLabels: downloadLabels
                }}
                form={{
                    main: <TrusteeForm />,
                    defaults: createFormDefaults,
                    validation: validation
                }}
                view={{
                    isView: commonBankruptcyTrusteeStore.isView,
                    toggleView: commonBankruptcyTrusteeStore.toggleView,
                    setView: commonBankruptcyTrusteeStore.setView,
                    canEdit: editPermissions
                }}
                routing={{
                    broadcastChannel: commonBankruptcyTrusteeStore.broadcastChannel
                }}
                toolbar={{
                    isDownloadingLabels: isDownloadingLabels
                }}
            />
        </>
    );
};
export default observer(Edit);
