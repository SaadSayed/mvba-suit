import * as yup from 'yup';
import {
    fileNameField,
    validateCheckbox,
    validateFileUpload,
    validateInput,
    validateSelect
} from '../../../../components/Form/validateSchema';

export const bankruptcyFileValidation = yup.object({
    FileType: validateSelect('File Type is required'),
    FileDescription: fileNameField,
    IsStamped: validateCheckbox('Is Stamped is required')
});

export const bankruptcyUploadFileValidation = yup.object({
    FileType: validateSelect('File Type is required'),
    FileDescription: fileNameField,
    IsStamped: validateCheckbox('Is Stamped is required'),
    File: validateFileUpload
});
