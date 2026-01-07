import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { FormPage } from '../../../../components/FormPage';
import BaseRouteMenu from '../../controls/BaseRouteMenu';
import {
    IBankruptcyFile,
    IBankruptcyFileFormData,
    IBankruptcyFileUploadFormData
} from '../interfaces';
import { getUploadFormDefaults } from './forms/getUploadFormDefaults';
import { getUpdateFormDefaults } from './forms/getUpdateFormDefaults';
import UploadForm from './forms/UploadForm';
import UpdateForm from './forms/UpdateForm';
import {
    bankruptcyFileValidation,
    bankruptcyUploadFileValidation
} from './validation';

const FileView = () => {
    const { fileStore } = useBankruptcyCaseStore();
    const pathname = location.pathname;
    const isNew = pathname.includes('new');
    fileStore.setView(false);

    return (
        <>
            <FormPage<
                IBankruptcyFile,
                IBankruptcyFileFormData | IBankruptcyFileUploadFormData
            >
                itemName="file"
                data={{
                    getItem: fileStore.getFile,
                    create: fileStore.uploadFile,
                    update: fileStore.updateFile,
                    delete: fileStore.deleteFile
                }}
                form={{
                    main: isNew ? <UploadForm /> : <UpdateForm />,
                    defaults: isNew
                        ? getUploadFormDefaults
                        : getUpdateFormDefaults,
                    validation: isNew
                        ? bankruptcyUploadFileValidation
                        : bankruptcyFileValidation
                }}
                view={{
                    isView: fileStore.isView,
                    toggleView: fileStore.toggleView,
                    setView: fileStore.setView,
                    canEdit: fileStore.data.canEdit
                }}
                routing={{
                    broadcastChannel: fileStore.broadcastChannel,
                    useSecondId: true,
                    setListId: fileStore.setListId
                }}
            />
        </>
    );
};
export default FileView;
