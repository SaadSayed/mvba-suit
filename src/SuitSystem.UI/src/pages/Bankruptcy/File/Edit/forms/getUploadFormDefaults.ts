import { IBankruptcyFileUploadFormData } from "../../interfaces";

export function getUploadFormDefaults(): IBankruptcyFileUploadFormData {
    return {
        File: [],
        FileType: '',
        FileDescription: '',
        IsStamped: false,
    }
}