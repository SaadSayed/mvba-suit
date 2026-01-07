export const isUndefinedOrNullOrEmpty = (val: unknown) => {
    return val === undefined || val === null || val === '';
};

export const isUndefinedOrNull = (val: unknown) => {
    return val === undefined || val === null;
};

export const isNullOrEmpty = (val: unknown): boolean => {
    return val === '' || val === null;
};

export const isNotUndefinedOrNullOrEmpty = (val: unknown) => {
    return val !== undefined && val !== null && val !== '';
};

export const isNotUndefinedOrNull = (val: unknown) => {
    return val !== undefined && val !== null;
};

//https://stackoverflow.com/questions/15900485/correct-way-to-convert-size-in-bytes-to-kb-mb-gb-in-javascript
const formatBytes = (bytes: number, index: number) => {
    if (bytes === 0) return '0 MB';

    const k = 1024;
    const dm = index < 0 ? 0 : index;
    const sizes = ['Bytes', 'KB', 'MB', 'GB', 'TB', 'PB', 'EB', 'ZB', 'YB'];

    const i = Math.floor(Math.log(bytes) / Math.log(k));

    return parseFloat((bytes / Math.pow(k, i)).toFixed(dm)) + ' ' + sizes[i];
};

export const convertBytesToMB = (bytes: number) => {
    return formatBytes(bytes, 2);
};
