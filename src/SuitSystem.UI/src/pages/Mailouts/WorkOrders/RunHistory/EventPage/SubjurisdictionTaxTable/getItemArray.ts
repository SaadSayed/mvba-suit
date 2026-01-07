import { IWorkOrderEventTotal } from "../../interface";

export function getItemArray(item: IWorkOrderEventTotal): string[] {
    return [
        item.subjurisdictionKey,
        item.envelopeCount,
        item.letterCount,
        item.propertyCount,
        item.totalBaseTax,
        item.totalCalculatedTax
    ];
}