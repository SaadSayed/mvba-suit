import { useParams } from 'react-router-dom';
import { Text } from '@fluentui/react-components';
import { IWorkOrderFile } from '../../../../../../app/interfaces/IFile';
import { useMailoutStore } from '../../../../../../app/stores/mailoutStore';
import Form from '../../../../../../components/Form';
import FileHeader from '../../../../../../components/Form/FileUpload/Display/FileHeader';
import { useEffect, useState } from 'react';
import { formatDate } from '../../../../../../app/utilities/date/formatDate';
import { IFileUploadFormNames } from '../../Upload/interface';

const EditForm = () => {
    const { fileStore } = useMailoutStore();
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    const [file, setFile] = useState<IWorkOrderFile>({
        id: '',
        workOrderId: '',
        name: '',
        extension: '',
        isPublic: false,
        description: '',
        createdBy: { label: '', value: '' },
        updatedBy: { label: '', value: '' },
        createDate: '',
        updateDate: '',
    });

    useEffect(() => {
        const getFile = async () => {
            if (id && id2) {
                const response = await fileStore.getFile(id2);
                if (response) {
                    setFile(response);
                }
            }
        };

        getFile();
    }, [id2]);

    return (
        <>
            <FileHeader file={file} />
            <Form.InputContainer>
                <Form.Input<IFileUploadFormNames> label="Description" name={'Description'} />
                <Form.Checkbox<IFileUploadFormNames> name="IsPublic" label="File is public" />
            </Form.InputContainer>
            <br />

            <Text>Created: {formatDate(file.createDate)}</Text><br />
            <Text>Created By: {file.createdBy.label}</Text> <br />
            <Text>Last Modified: {formatDate(file.updateDate)}</Text><br />
            <Text>Last Modified By: {file.updatedBy.label}</Text>
        </>
    );
};
export default EditForm;
