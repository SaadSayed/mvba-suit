import { formatAsCurrency } from "../../../../app/utilities/text/formatAsCurrency";
import { IBankruptcyPropertyAccount } from "../interfaces";
import { calculateTotalTax } from "./calculateTotalTax";

export function getItemArr(account: IBankruptcyPropertyAccount): string[] {
    return [
        account.accountNumber,
        account.geoNumber,
        account.jurisdiction.label,
       formatAsCurrency(calculateTotalTax(account.taxRecords))
    ]
}