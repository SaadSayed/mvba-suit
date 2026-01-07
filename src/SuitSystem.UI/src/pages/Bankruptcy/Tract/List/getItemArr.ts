import { formatDate } from "../../../../app/utilities/date/formatDate";
import { formatCurrency } from "../../../../components/Form/Currency/CurrencyInput";
import { IBankruptcyTract } from "../interfaces";

export function getItemArr(tract: IBankruptcyTract): string[] {
    const jurisiction = tract.jurisdictions.map(j => j.label).join(", ");
    const dateOfLastClaim = tract.dateOfLastClaim ? formatDate(tract.dateOfLastClaim) : "";
    return [
        tract.displayOrderNumber,
        jurisiction,
        tract.accountNumber,
        tract.isActive ? "Active" : "Inactive",
        tract.assessedName,
        tract.propertyDescription,
        tract.situsAddress.singleLineAddress,
        formatCurrency(tract.baseTax),
        formatCurrency(tract.totalTax),
        dateOfLastClaim,
    ];
}