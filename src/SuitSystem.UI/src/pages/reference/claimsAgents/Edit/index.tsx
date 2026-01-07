import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../app/stores/store';
import { FormPage } from '../../../../components/FormPage';
import { createFormDefaults } from './createFormDefaults';
import { validation } from './validation';
import { bankruptcyChangeDataPermissions } from '../../../../components/layout/Menu/ReferenceMenu/permissions';
import { useBankruptcyReferenceStore } from '../../../../app/stores/bankruptcyReferenceStore/store';
import ClaimAgentForm from './ClaimAgentForm';
import { IClaimAgent } from '../interfaces';
import { IClaimAgentFormData } from './interfaces';
import Title from '../../../../components/layout/Title';

const Edit = () => {
    const { userStore } = useStore();
    const { claimAgentStore } = useBankruptcyReferenceStore();
    const {
        getClaimAgent,
        updateClaimAgent,
        createClaimAgent,
        deleteClaimAgent,
        downloadLabels,
        isDownloadingLabels
    } = claimAgentStore;
    const editPermissions = bankruptcyChangeDataPermissions(
        userStore.effectivePermissions
    );

    return (
        <>
            <Title
                title={{
                    text: 'Claims Agents'
                }}
            />
            <FormPage<IClaimAgent, IClaimAgentFormData>
                itemName="claim agent"
                data={{
                    getItem: getClaimAgent,
                    create: createClaimAgent,
                    update: updateClaimAgent,
                    delete: deleteClaimAgent,
                    downloadPrintLabels: downloadLabels
                }}
                form={{
                    main: <ClaimAgentForm />,
                    defaults: createFormDefaults,
                    validation: validation
                }}
                view={{
                    isView: claimAgentStore.isView,
                    toggleView: claimAgentStore.toggleView,
                    setView: claimAgentStore.setView,
                    canEdit: editPermissions
                }}
                routing={{
                    broadcastChannel: claimAgentStore.broadcastChannel
                }}
                toolbar={{
                    isDownloadingLabels: isDownloadingLabels
                }}
            />
        </>
    );
};
export default observer(Edit);
