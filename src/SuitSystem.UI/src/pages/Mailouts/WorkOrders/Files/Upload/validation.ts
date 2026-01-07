import * as yup from 'yup';
import { validateFileUpload } from '../../../../../components/Form/validateSchema';

export enum UploadFormErrors {
    FileDescriptionLength = "File Description must be at most 200 characters.",
    FileDescriptionRequired = "File Description is required."
}

export const validationSchema = yup.object({
    Description: yup
        .string()
        .nullable()
        .max(200, UploadFormErrors.FileDescriptionLength)
        .required(UploadFormErrors.FileDescriptionRequired),
    IsPublic: yup.boolean().required(),
    File: validateFileUpload
}).required();

export const validationSchemaForEdit = yup.object({
    Description: yup
        .string()
        .nullable()
        .max(200, UploadFormErrors.FileDescriptionLength)
        .required(UploadFormErrors.FileDescriptionRequired),
    IsPublic: yup.boolean().required(),
}).required();