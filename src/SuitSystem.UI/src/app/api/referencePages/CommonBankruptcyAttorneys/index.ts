import { createAttorney } from "./createAttorney";
import { deleteAttorneys } from "./deleteAttorneys";
import { downloadPrintLabels } from "./downloadPrintLabels";
import { getAttorney } from "./getAttorney";
import { getAttorneyList } from "./getAttorneyList";
import { updateAttorney } from "./updateAttorney";

export default {
    getList: getAttorneyList,
    getAttorney,
    create: createAttorney,
    update: updateAttorney,
    delete: deleteAttorneys,
    downloadLabels: downloadPrintLabels
}