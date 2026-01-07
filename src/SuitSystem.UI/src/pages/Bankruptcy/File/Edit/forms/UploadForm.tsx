import { observer } from 'mobx-react-lite';
import Form from '../../../../../components/Form';
import { IBankruptcyFileUploadFormNames } from '../../interfaces';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';

const UploadForm = () => {
    const { fileStore } = useBankruptcyCaseStore();

    return (
        <>
            <Form.InputContainer>
                <Form.SubHeading text="Upload File" />
                <Form.Spacer />
                <Form.Input<IBankruptcyFileUploadFormNames>
                    label="Description"
                    name={'FileDescription'}
                    formWidth={Form.FormWidth.Large}
                />
                <Form.Select<IBankruptcyFileUploadFormNames>
                    name="FileType"
                    label="File Type"
                    list={fileStore.fileTypeList}
                />
                <Form.FileUpload name="File" />
                <Form.Checkbox<IBankruptcyFileUploadFormNames>
                    name="IsStamped"
                    label="File-Stamped"
                />
                <br />
            </Form.InputContainer>
        </>
    );
};
export default observer(UploadForm);
