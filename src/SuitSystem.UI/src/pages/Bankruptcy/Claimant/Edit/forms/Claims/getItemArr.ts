
import { formatDate } from "../../../../../../app/utilities/date/formatDate";
import { formatAsCurrency } from "../../../../../../app/utilities/text/formatAsCurrency";
import { IBankruptcyClaim } from "../../../interfaces";

export function getItemArr(claim: IBankruptcyClaim): string[] {
    const { event,  bankruptcyPropertyAccount, baseTax, totalDue, yearsDue, estimatedYears } = claim;
    const eventStr = event.document.label ??  '';
    const propertyAccountStr = bankruptcyPropertyAccount?.label ??  '';
    const date = event.createDate ? formatDate(event.createDate) : '';
    const baseTaxStr = baseTax ? `${formatAsCurrency(baseTax)}` : '';
    const totalDueStr = totalDue ? `${formatAsCurrency(totalDue)}` : '';
    const yearsDueStr = yearsDue
    const estimatedYearsStr = estimatedYears 

    return [eventStr, propertyAccountStr, date, baseTaxStr, totalDueStr, yearsDueStr, estimatedYearsStr];
}