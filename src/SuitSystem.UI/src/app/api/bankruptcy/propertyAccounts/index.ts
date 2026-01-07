import { getSubjurisdictionList } from "../../lists/getSubjurisdictionList";
import { calculateTaxes } from "./calculateTaxes";
import { createAccount } from "./createAccount";
import { createEstimatedTaxRecords } from "./createEstimatedTaxRecords";
import { createFromPropertyAccounts } from "./createFromPropertyAccounts";
import { deleteAccount } from "./deleteAccount";
import { deleteAllTaxRecords } from "./deleteAllTaxRecords";
import { deleteTaxRecord } from "./deleteTaxRecord";
import { deleteTaxRecordsByYear } from "./deleteTaxRecordsByYear";
import { getAccount } from "./getAccount";
import { getAccounList } from "./getAccountList";
import { setIsActive } from "./setIsActive";
import { updateAccountInfo, updateAccountTaxRecords } from "./updateAccount";

export default {
    createAccount,
    getAccount,
    updateAccountTaxRecords,
    updateAccountInfo,
    deleteAccount,
    getAccounList,
    setIsActive,
    calculateTaxes,
    getSubjurisdictionList,
    deleteTaxRecord,
    deleteAllTaxRecords,
    deleteTaxRecordsByYear,
    createFromPropertyAccounts,
    createEstimatedTaxRecords
}