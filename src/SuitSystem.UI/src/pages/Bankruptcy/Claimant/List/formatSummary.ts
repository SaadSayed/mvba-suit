import { formatDate } from "../../../../app/utilities/date/formatDate";
import { formatAsCurrency } from "../../../../app/utilities/text/formatAsCurrency";
import { IBankruptcySummaries } from "../interfaces";

export function formatSummary(summary: IBankruptcySummaries): string {
    if (!summary || !summary.label) return '';  
    const { label, baseTax, eventDate, totalAmountClaimed, hasEstimatedTaxes } = summary;
    const eventDateStr = eventDate ? `${formatDate(eventDate)} ` : '';
    const baseTaxStr = baseTax ? ` - ${formatAsCurrency(baseTax)} BT` : '';
    const totalAmountClaimedStr = totalAmountClaimed ? `${formatAsCurrency(totalAmountClaimed)}  TD` : '';
  
    return `${eventDateStr} ${baseTaxStr} ${totalAmountClaimedStr}`;
}