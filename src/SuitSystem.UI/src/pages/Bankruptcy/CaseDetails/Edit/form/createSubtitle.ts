import { IBankruptcyCase } from "../../interfaces";

export function createSubtitle(caseDetails: IBankruptcyCase | undefined): string {
    return caseDetails?.caseNumber ?? 'New Case';
}