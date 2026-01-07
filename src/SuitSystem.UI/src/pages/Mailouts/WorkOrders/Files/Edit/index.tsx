import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import { IWorkOrderFile } from '../../../../../app/interfaces/IFile';
import EditForm from './forms/Form';
import {
    validationSchema,
    validationSchemaForEdit
} from '../Upload/validation';
import { IFileEditFormData, IFileUploadFormData } from '../Upload/interface';
import { FormPage } from '../../../../../components/FormPage';
import UploadForm from '../Upload/UploadForm';
import { getUploadFormDefaults } from './forms/getUploadFormDefaults';
import { getUpdateFormDefaults } from './forms/getUpdateFormDefaults';

const EditFile = () => {
    const { fileStore } = useMailoutStore();
    fileStore.setView(false);
    const pathname = location.pathname;
    const isNew = pathname.includes('new');

    return (
        <>
            <FormPage<IWorkOrderFile, IFileEditFormData | IFileUploadFormData>
                itemName="file"
                data={{
                    getItem: fileStore.getFile,
                    create: fileStore.uploadFile,
                    update: fileStore.updateFile,
                    delete: fileStore.deleteFile
                }}
                form={{
                    main: isNew ? <UploadForm /> : <EditForm />,
                    defaults: isNew ? getUploadFormDefaults : getUpdateFormDefaults,
                    validation: isNew ? validationSchema : validationSchemaForEdit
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
export default EditFile;
