import { getTrustee } from "./getTrustee";
import { createTrustee } from "./createTrustee";
import { updateTrustee } from "./updateTrustee";
import { deleteTrustees } from "./deleteTrustees";
import { downloadPrintLabels } from "./downloadPrintLabels";
import { getTrusteeList } from "./getTrusteeList";

export default {
    getList: getTrusteeList,
    getTrustee,
    create: createTrustee,
    update: updateTrustee,
    delete: deleteTrustees,
    downloadLabels: downloadPrintLabels 
}