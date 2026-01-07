// https://www.flightpedia.org/convert/50-megabytes-to-bytes.html;
export const MAX_FILE_SIZE = 52428800;

export interface IFileType {
    ext: string;
    MIME: string;
}

// https://stackoverflow.com/questions/4212861/what-is-a-correct-mime-type-for-docx-pptx-etc
export const SUPPORTED_FILE_TYPES: IFileType[] = [
    // Images
    { ext: 'jpg', MIME: 'image/jpg' },
    { ext: 'jpeg', MIME: 'image/jpeg' },
    { ext: 'gif', MIME: 'image/gif' },
    { ext: 'png', MIME: 'image/png' },

    // MS Office PowerPoint
    { ext: 'ppt', MIME: 'application/vnd.ms-powerpoint' },
    { ext: 'pot', MIME: 'application/vnd.ms-powerpoint' },
    { ext: 'pps', MIME: 'application/vnd.ms-powerpoint' },
    { ext: 'ppa', MIME: 'application/vnd.ms-powerpoint' },

    {
        ext: 'pptx',
        MIME: 'application/vnd.openxmlformats-officedocument.presentationml.presentation'
    },
    {
        ext: 'potx',
        MIME: 'application/vnd.openxmlformats-officedocument.presentationml.template'
    },
    {
        ext: 'ppsx',
        MIME: 'application/vnd.openxmlformats-officedocument.presentationml.slideshow'
    },
    {
        ext: 'ppam',
        MIME: 'application/vnd.ms-powerpoint.addin.macroEnabled.12'
    },
    {
        ext: 'pptm',
        MIME: 'application/vnd.ms-powerpoint.presentation.macroEnabled.12'
    },
    {
        ext: 'mpotm',
        MIME: 'application/vnd.ms-powerpoint.template.macroEnabled.12'
    },
    {
        ext: 'ppsm',
        MIME: 'application/vnd.ms-powerpoint.slideshow.macroEnabled.12'
    },

    // MS Office Excel
    { ext: 'xls', MIME: 'application/vnd.ms-excel' },
    { ext: 'xlt', MIME: 'application/vnd.ms-excel' },
    { ext: 'xla', MIME: 'application/vnd.ms-excel' },

    {
        ext: 'xlsx',
        MIME: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
    },
    {
        ext: 'xltx',
        MIME: 'application/vnd.openxmlformats-officedocument.spreadsheetml.template'
    },
    { ext: 'xlsm', MIME: 'application/vnd.ms-excel.sheet.macroEnabled.12' },
    { ext: 'xltm', MIME: 'application/vnd.ms-excel.template.macroEnabled.12' },
    { ext: 'xlam', MIME: 'application/vnd.ms-excel.addin.macroEnabled.12' },
    {
        ext: 'xlsb',
        MIME: 'application/vnd.ms-excel.sheet.binary.macroEnabled.12'
    },

    // MS Office Word
    { ext: 'doc', MIME: 'application/msword' },
    { ext: 'dot', MIME: 'application/msword' },

    {
        ext: 'docx',
        MIME: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document'
    },
    {
        ext: 'dotx',
        MIME: 'application/vnd.openxmlformats-officedocument.wordprocessingml.template'
    },
    { ext: 'docm', MIME: 'application/vnd.ms-word.document.macroEnabled.12' },
    { ext: 'dotm', MIME: 'application/vnd.ms-word.template.macroEnabled.12' },

    // Adobe
    { ext: 'pdf', MIME: 'application/pdf' },

    // Texzt files
    { ext: 'txt', MIME: 'text/plain' },

    // Outlook file types
    { ext: 'msg', MIME: 'application/vnd.ms-outlook' },
    { ext: 'eml', MIME: 'application/octet-stream' },
    { ext: 'oft', MIME: 'application/vnd.ms-outlook' },

    // csv files
    { ext: 'csv', MIME: 'text/csv' }
];
