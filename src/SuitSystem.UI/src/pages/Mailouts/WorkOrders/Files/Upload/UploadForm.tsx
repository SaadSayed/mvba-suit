import Form from '../../../../../components/Form';
import { IFileUploadFormNames } from './interface';

const UploadForm = () => {
    return (
        <Form.InputContainer>
            <Form.Input<IFileUploadFormNames> label="Description" name={'Description'} />
            <Form.FileUpload name="File" />
            <Form.Checkbox<IFileUploadFormNames>
                name="IsPublic"
                label="File is public"
            />
        </Form.InputContainer>
    );
};
export default UploadForm;