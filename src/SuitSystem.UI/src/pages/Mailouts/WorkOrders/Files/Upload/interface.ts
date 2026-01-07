import { validationSchema, validationSchemaForEdit } from "./validation";
import * as yup from 'yup';

export type IFileUploadFormData = {
    Description: string;
    IsPublic: boolean;
    File: File[];
    
}   
export type IFileEditFormData = yup.Asserts<typeof validationSchemaForEdit>
export type IFileUploadFormNames = keyof IFileUploadFormData;