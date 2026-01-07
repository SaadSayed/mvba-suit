import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../app/stores/store';
import { FormPage } from '../../../../components/FormPage';
import AttorneyForm from './AttorneyForm';
import { createFormDefaults } from './createFormDefaults';
import { validation } from './validation';
import { ICommonBankruptcyAttorney } from '../interface';
import { ICommonBankruptcyAttorneyFormData } from './interfaces';
import { bankruptcyChangeDataPermissions } from '../../../../components/layout/Menu/ReferenceMenu/permissions';
import { useBankruptcyReferenceStore } from '../../../../app/stores/bankruptcyReferenceStore/store';
import Title from '../../../../components/layout/Title';

const Edit = () => {
    const { userStore, layoutStore } = useStore();
    const { commonBankruptcyAttorneyStore } = useBankruptcyReferenceStore();
    const {
        getAttorney,
        updateAttorney,
        createAttorney,
        deleteAttorney,
        downloadLabels,
        isDownloadingLabels
    } = commonBankruptcyAttorneyStore;
    const editPermissions = bankruptcyChangeDataPermissions(
        userStore.effectivePermissions
    );

    return (
        <>
            <Title
                title={{
                    text: 'Common Attorneys'
                }}
            />
            <FormPage<ICommonBankruptcyAttorney, ICommonBankruptcyAttorneyFormData>
                itemName="attorney"
                data={{
                    getItem: getAttorney,
                    create: createAttorney,
                    update: updateAttorney,
                    delete: deleteAttorney,
                    downloadPrintLabels: downloadLabels
                }}
                form={{
                    main: <AttorneyForm />,
                    defaults: createFormDefaults,
                    validation: validation
                }}
                view={{
                    isView: commonBankruptcyAttorneyStore.isView,
                    toggleView: commonBankruptcyAttorneyStore.toggleView,
                    setView: commonBankruptcyAttorneyStore.setView,
                    canEdit: editPermissions
                }}
                routing={{
                    broadcastChannel: commonBankruptcyAttorneyStore.broadcastChannel
                }}
                toolbar={{
                    isDownloadingLabels: isDownloadingLabels
                }}
            />
        </>
    );
};
export default observer(Edit);
