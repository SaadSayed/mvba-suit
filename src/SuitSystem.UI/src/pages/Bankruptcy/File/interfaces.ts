import { IListOption } from "../../../app/interfaces/IListOption";
import * as yup from "yup";
import { bankruptcyFileValidation } from "./Edit/validation";
import { IFile } from "../../../app/interfaces/IFile";

export interface IBankruptcyFile extends IFile {
        fileType: IListOption;
        isStamped: boolean;
        lastUpdatedBy: IListOption;
        lastUpdatedAt: string;
        fileDescription: string;
}

export type IBankruptcyFileFormData = yup.Asserts<typeof bankruptcyFileValidation>;

export interface IBankruptcyFileUploadFormData extends IBankruptcyFileFormData {
    File: File[];
}
export type IBankruptcyFileFormNames = keyof IBankruptcyFileFormData;
export type IBankruptcyFileUploadFormNames = keyof IBankruptcyFileUploadFormData;