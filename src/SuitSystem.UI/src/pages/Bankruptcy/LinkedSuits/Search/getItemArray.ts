import { ILinkedSuit } from "../interfaces";

export function getItemArray(item:ILinkedSuit ): string[] {
    return [
        item.caseNumber,
        item.caseStatus,
        item.defendants,
        item.propertyAccountDetails,
        item.alreadyInBankruptcy ? 'Yes' : 'No'
    ];
}