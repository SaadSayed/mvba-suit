import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../app/stores/store';
import { IClerk } from '../../../../app/interfaces/IClerk';
import { IClerkFormData } from './interfaces';
import { FormPage } from '../../../../components/FormPage';
import ClerkForm from './ClerkForm';
import { createFormDefaults } from './createFormDefaults';
import { newValidationSchema } from './validation';
import { userHasReferencePageEditPermission } from '../../userPermissions';
import { useSuitReferenceStore } from '../../../../app/stores/suitReferenceStore/store';
import Title from '../../../../components/layout/Title';

const Edit = () => {
    const { userStore } = useStore();
    const { clerkStore } = useSuitReferenceStore();
    const {
        getClerkById,
        updateClerk,
        createClerk,
        deleteMultipleClerks,
        isDownloadingLabels,
        downloadLabels
    } = clerkStore;

    const editPermissions = userHasReferencePageEditPermission(
        userStore.effectivePermissions
    );
    clerkStore.setEditPermission(editPermissions);
    return (
        <>
            <Title
                title={{ text: 'Clerk' }}
                layout={{ faviconName: 'suit_favicon.png', tabTitle: 'Clerks' }}
            />
            <FormPage<IClerk, IClerkFormData>
                itemName="clerk"
                data={{
                    getItem: getClerkById,
                    create: createClerk,
                    update: updateClerk,
                    delete: deleteMultipleClerks,
                    downloadPrintLabels: downloadLabels
                }}
                form={{
                    main: <ClerkForm />,
                    defaults: createFormDefaults,
                    validation: newValidationSchema
                }}
                view={{
                    isView: clerkStore.isView,
                    toggleView: clerkStore.toggleView,
                    setView: clerkStore.setView,
                    canEdit: editPermissions
                }}
                routing={{
                    broadcastChannel: clerkStore.broadcastChannel
                }}
                toolbar={{
                    isDownloadingLabels: isDownloadingLabels
                }}
            />
        </>
    );
};
export default observer(Edit);
