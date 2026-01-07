import { deleteFile } from "./deleteFile";
import { downLoadFile } from "./downloadFile";
import { getFile } from "./getFile";
import { getFileList } from "./getFileList";
import { getFileTypes } from "./getFileTypes";
import { updateFile } from "./updateFile";
import { uploadFile } from "./uploadFile";

export default {
    list: getFileList,
    get: getFile,
    getFileTypes,
    update: updateFile,
    download: downLoadFile,
    upload: uploadFile,
    delete: deleteFile,
}