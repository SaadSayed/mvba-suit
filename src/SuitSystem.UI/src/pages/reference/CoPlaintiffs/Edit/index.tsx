import { observer } from 'mobx-react-lite';
import {
    ICoPlaintiff,
    ICoPlaintiffListItem
} from '../../../../app/interfaces/ICoPlaintiff';
import { useStore } from '../../../../app/stores/store';
import { CoPlaintiffFormData } from './interfaces';
import { userHasReferencePageEditPermission } from '../../userPermissions';
import { FormPage } from '../../../../components/FormPage';
import CoPlaintiffForm from './CoPlaintiffForm';
import { getDefaults } from './utils';
import { validation } from './validation';
import AmountTypeTable from '../AmountTypeTable';
import { useSuitReferenceStore } from '../../../../app/stores/suitReferenceStore/store';
import Title from '../../../../components/layout/Title';

const Edit = () => {
    const { userStore, layoutStore } = useStore();
    const { coPlaintiffStore } = useSuitReferenceStore();
    const {
        getCoPlaintiffById,
        updateCoPlaintiff,
        createCoPlaintiff,
        deleteMultipleCoPlaintiffs,
        downloadLabels,
        isDownloadingLabels
    } = coPlaintiffStore;
    const editPermissions = userHasReferencePageEditPermission(
        userStore.effectivePermissions
    );
    coPlaintiffStore.setEditPermission(editPermissions);
    return (
        <>
            <Title
                title={{ text: 'Co-Plaintiff' }}
                layout={{
                    faviconName: 'suit_favicon.png',
                    tabTitle: 'Co-Plaintiff'
                }}
            />
            <FormPage<ICoPlaintiff | ICoPlaintiffListItem, CoPlaintiffFormData>
                itemName="co-plaintiff"
                data={{
                    getItem: getCoPlaintiffById,
                    create: createCoPlaintiff,
                    update: updateCoPlaintiff,
                    delete: deleteMultipleCoPlaintiffs,
                    downloadPrintLabels: downloadLabels
                }}
                form={{
                    main: <CoPlaintiffForm />,
                    defaults: getDefaults,
                    validation: validation,
                    nonFormContent: <AmountTypeTable />
                }}
                view={{
                    isView: coPlaintiffStore.isView,
                    toggleView: coPlaintiffStore.toggleView,
                    setView: coPlaintiffStore.setView,
                    canEdit: editPermissions
                }}
                routing={{
                    broadcastChannel: coPlaintiffStore.broadcastChannel
                }}
                toolbar={{
                    isDownloadingLabels: isDownloadingLabels
                }}
            />
        </>
    );
};
export default observer(Edit);
