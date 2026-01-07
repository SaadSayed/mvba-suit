import { createCoPlaintiff } from './createCoPlaintiff';
import { getCoPlaintiffList } from './getCoPlaintiffList';
import { getCoPlaintiff } from './getCoPlaintiff';
import { deleteMultipleCoPlaintiffs } from './deleteMultipleCoPlaintiffs';
import { downloadPrintLabels } from './downloadPrintLabels';
import { updateCoPlaintiff } from './updateCoPlaintiff';
import { createAmountType } from "./createAmountType";
import { updateAmountType } from "./updateAmountType";

export default {
    getList: getCoPlaintiffList,
    get: getCoPlaintiff,
    create: createCoPlaintiff,
    createAmountType,
    updateAmountType,
    update: updateCoPlaintiff,
    deleteMultiple: deleteMultipleCoPlaintiffs,
    downloadPrintLabels: downloadPrintLabels
}