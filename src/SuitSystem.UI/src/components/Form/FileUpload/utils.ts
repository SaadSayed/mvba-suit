import { DefaultExtensionType } from 'react-file-icon';
import { SUPPORTED_FILE_TYPES, IFileType, MAX_FILE_SIZE } from './constants';

/**
 * getFileExtension
 * @param file FIle
 * @returns 'xlsx' | 'pdf' ... etc
 */
export function getFileExtension(file: File): DefaultExtensionType | string {
    return getFileExtensionFromString(file.name);
}

export function getFileExtensionFromString(name: string): DefaultExtensionType | string {
    // https://stackoverflow.com/questions/190852/how-can-i-get-file-extensions-with-javascript/12900504#12900504
    return name.slice(((name.lastIndexOf('.') - 1) >>> 0) + 2);
 
}

/**
 * isSupportedFileType
 * @param file File
 * @returns returns true if the file type is on the SUPPORTED_FILE_TYPES list.
 */
export function isSupportedFileTypes(files: File[] | []): boolean {
    // Look for an unsupported type.
    const notSupported = (file: File) => !SUPPORTED_FILE_TYPES.find((fileType: IFileType) => fileType.MIME === file.type);
    return !files.some(notSupported);
}

/**
 * isSupportedFileSizes (MAX_SIZE = 50 mb)
 * @param files File 
 * @returns false if one file size is too big.
 */
export function isSupportedFileSizes(files: File[] | []): boolean {
    // Look for a file that is too big.
    const tooBig = (file: File) => file.size >= MAX_FILE_SIZE;
    return !files.some(tooBig);
}
