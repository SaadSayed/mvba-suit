import { ILinkedSuit } from "../../../../pages/Bankruptcy/LinkedSuits/interfaces";
import { PropertyAccountInSuitsForBankruptcyReactModel } from "../../../../TypeScript/PropertyAccountInSuitsForBankruptcyReactModel";

export function APItoLinkSuit(api: PropertyAccountInSuitsForBankruptcyReactModel): ILinkedSuit {
    return {
        id: api.CaseId,
        alreadyInBankruptcy: api.AlreadyInBankruptcy,
        caseNumber: api.CaseNumber,
        defendants: api.Defendants,
        propertyAccountDetails: api.PropertyAccountDetails,
        caseStatus: api.CaseStatus,
    };
}