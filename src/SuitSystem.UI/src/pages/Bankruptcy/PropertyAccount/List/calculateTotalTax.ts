import { forEach } from "lodash";
import { IBankruptcyTaxRecord } from "../interfaces";

export function calculateTotalTax(taxRecords: Array<IBankruptcyTaxRecord>) {
    let total = 0;
    forEach(taxRecords, (taxRecord) => {
        if (!taxRecord.isTotal && !taxRecord.isSubTotal) {
            total += parseFloat(taxRecord.totalDue);
        }
    });
    return total;
}