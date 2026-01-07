import { IDocumentGenerationResult } from "./interfaces";


export function getItemArr(result: IDocumentGenerationResult): string[] {
    return [
        result.claimant.label,
        result.documentType.label,
        result.status.Text
    ];
}