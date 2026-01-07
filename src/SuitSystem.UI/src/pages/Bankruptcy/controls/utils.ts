import { IBankruptcyCase } from "../CaseDetails/interfaces";

export function createBankruptcySubtitle(
    bankruptcyCase: IBankruptcyCase,
    subtitle: string
) {
    return `${bankruptcyCase?.caseNumber}: ${subtitle}`;
}