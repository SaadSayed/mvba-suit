import { observer } from 'mobx-react-lite';
import {
    convertNewspaperListItemToDefaultValues,
    INewspaperFormData,
    validationSchema
} from './validation';
import { INewspaper } from '../INewspaper';
import { newspaperEditPermission } from '../routes';
import { FormPage } from '../../../../components/FormPage';
import NewspaperForm from './NewspaperForm';
import { useSuitReferenceStore } from '../../../../app/stores/suitReferenceStore/store';
import Title from '../../../../components/layout/Title';

const Edit = () => {
    const { newspaperStore } = useSuitReferenceStore();
    const {
        getNewspaperById,
        updateNewspaper,
        createNewspaper,
        deleteMultipleNewspapers,
        downloadPrintLabels,
        isDownloadingLabels
    } = newspaperStore;
    const editPermissions = newspaperEditPermission;
    newspaperStore.setEditPermission(editPermissions);
    return (
        <>
            <Title
                title={{ text: 'Newspaper' }}
                layout={{
                    faviconName: 'suit_favicon.png',
                    tabTitle: 'Newspaper'
                }}
            />
            <FormPage<INewspaper, INewspaperFormData>
                itemName="newspaper"
                data={{
                    getItem: getNewspaperById,
                    create: createNewspaper,
                    update: updateNewspaper,
                    delete: deleteMultipleNewspapers,
                    downloadPrintLabels: downloadPrintLabels
                }}
                form={{
                    main: <NewspaperForm />,
                    defaults: convertNewspaperListItemToDefaultValues,
                    validation: validationSchema
                }}
                view={{
                    isView: newspaperStore.isView,
                    toggleView: newspaperStore.toggleView,
                    setView: newspaperStore.setView,
                    canEdit: editPermissions
                }}
                routing={{
                    broadcastChannel: newspaperStore.broadcastChannel
                }}
                toolbar={{
                    isDownloadingLabels: isDownloadingLabels
                }}
            />
        </>
    );
};
export default observer(Edit);
