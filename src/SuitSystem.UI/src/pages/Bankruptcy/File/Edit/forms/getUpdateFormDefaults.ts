import { IBankruptcyFile, IBankruptcyFileFormData } from "../../interfaces";

export function getUpdateFormDefaults(file: IBankruptcyFile): IBankruptcyFileFormData {
    return {
        FileType: file.fileType.value,
        FileDescription: file.fileDescription,
        IsStamped: file.isStamped,
    }

}