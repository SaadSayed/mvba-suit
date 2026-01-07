import { observer } from 'mobx-react-lite';
import Form from '../../../../../components/Form';
import { IBankruptcyFile, IBankruptcyFileFormNames } from '../../interfaces';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';
import { FileIcon } from '../../../../../components/icons';
import { useParams } from "react-router-dom";
import { useEffect, useState } from 'react';
import { Subtitle2 } from '@fluentui/react-components';
import { formatDate } from '../../../../../app/utilities/date/formatDate';
import { Text } from '../../../../../components/typography/Text';
import FileHeader from '../../../../../components/Form/FileUpload/Display/FileHeader';

const UpdateForm = () => {
    const { fileStore } = useBankruptcyCaseStore();
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    const [file, setFile] = useState<IBankruptcyFile>({
        id: '',
        name: '',
        fileDescription: '',
        extension: '',
        fileType: { label: '', value: '' },
        isStamped: false,
        lastUpdatedAt: '', // new Date(),
        lastUpdatedBy: { label: '', value: '' }
    });

    /**
     * API call for GET file is not following the standard API pattern of GET with an ID.
     * Instead, it uses a POST request with a request body.
     * This function handles the retrieval of a file by its ID and the associated bankruptcy case ID
     * https://github.com/mvbalaw/mvba-suit/issues/874
     * @param fileId
     * @returns IBankruptcyFile | undefined
     */
    const handleFileGet = async (fileId: string): Promise<IBankruptcyFile | undefined> => {
        if (!id) {
            return undefined;
        }
        return await fileStore.getFile(fileId);
    };

    useEffect(() => {
        const getFile = async () => {
            if (id && id2) {
                const response = await handleFileGet(id2);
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
                <Form.Input<IBankruptcyFileFormNames>
                    label="Description"
                    name={'FileDescription'}
                    formWidth={Form.FormWidth.Large}
                />
                <Form.Select<IBankruptcyFileFormNames>
                    name="FileType"
                    label="File Type"
                    list={fileStore.fileTypeList}
                />
                <Form.Checkbox<IBankruptcyFileFormNames>
                    name="IsStamped"
                    label="File-Stamped"
                />
            </Form.InputContainer>
            <br />
            <Text>Last Modified: {formatDate(file?.lastUpdatedAt, 'MM/dd/yyyy hh:mm a')}</Text><br />
            <Text>Last Modified By: {file?.lastUpdatedBy?.label}</Text>
            <br/> 
            <br />
        </>
    );
};
export default observer(UpdateForm);
